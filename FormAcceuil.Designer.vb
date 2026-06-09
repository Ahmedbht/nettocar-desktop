<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FormAcceuil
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
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.MenuToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.QuitterToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GestionToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AgencesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ServicesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProduitsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.EmployesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GestionDeStockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AlertDeStockToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.FournisseursToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClientToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PromotionsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.OperationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.InterventionsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VoituresToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.VentesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ConsultationToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatistiquesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ParametresToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.AideToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblVentesToday = New System.Windows.Forms.Label()
        Me.lblCAToday = New System.Windows.Forms.Label()
        Me.lblStockAlerts = New System.Windows.Forms.Label()
        Me.lblInterventionsAttente = New System.Windows.Forms.Label()
        Me.AbonnementToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuStrip1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuToolStripMenuItem, Me.GestionToolStripMenuItem, Me.OperationToolStripMenuItem, Me.ConsultationToolStripMenuItem, Me.StatistiquesToolStripMenuItem, Me.ParametresToolStripMenuItem, Me.AideToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1053, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'MenuToolStripMenuItem
        '
        Me.MenuToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.QuitterToolStripMenuItem})
        Me.MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        Me.MenuToolStripMenuItem.Size = New System.Drawing.Size(69, 29)
        Me.MenuToolStripMenuItem.Text = "Menu"
        '
        'QuitterToolStripMenuItem
        '
        Me.QuitterToolStripMenuItem.Name = "QuitterToolStripMenuItem"
        Me.QuitterToolStripMenuItem.Size = New System.Drawing.Size(139, 30)
        Me.QuitterToolStripMenuItem.Text = "Quitter"
        '
        'GestionToolStripMenuItem
        '
        Me.GestionToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AgencesToolStripMenuItem, Me.ServicesToolStripMenuItem, Me.ProduitsToolStripMenuItem, Me.EmployesToolStripMenuItem, Me.GestionDeStockToolStripMenuItem, Me.FournisseursToolStripMenuItem, Me.ClientToolStripMenuItem, Me.PromotionsToolStripMenuItem, Me.AbonnementToolStripMenuItem})
        Me.GestionToolStripMenuItem.Name = "GestionToolStripMenuItem"
        Me.GestionToolStripMenuItem.Size = New System.Drawing.Size(84, 29)
        Me.GestionToolStripMenuItem.Text = "Gestion"
        '
        'AgencesToolStripMenuItem
        '
        Me.AgencesToolStripMenuItem.Name = "AgencesToolStripMenuItem"
        Me.AgencesToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.AgencesToolStripMenuItem.Text = "Agences"
        '
        'ServicesToolStripMenuItem
        '
        Me.ServicesToolStripMenuItem.Name = "ServicesToolStripMenuItem"
        Me.ServicesToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.ServicesToolStripMenuItem.Text = "Services"
        '
        'ProduitsToolStripMenuItem
        '
        Me.ProduitsToolStripMenuItem.Name = "ProduitsToolStripMenuItem"
        Me.ProduitsToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.ProduitsToolStripMenuItem.Text = "Produits"
        '
        'EmployesToolStripMenuItem
        '
        Me.EmployesToolStripMenuItem.Name = "EmployesToolStripMenuItem"
        Me.EmployesToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.EmployesToolStripMenuItem.Text = "Employes"
        '
        'GestionDeStockToolStripMenuItem
        '
        Me.GestionDeStockToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.AlertDeStockToolStripMenuItem})
        Me.GestionDeStockToolStripMenuItem.Name = "GestionDeStockToolStripMenuItem"
        Me.GestionDeStockToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.GestionDeStockToolStripMenuItem.Text = "Gestion de Stock"
        '
        'AlertDeStockToolStripMenuItem
        '
        Me.AlertDeStockToolStripMenuItem.Name = "AlertDeStockToolStripMenuItem"
        Me.AlertDeStockToolStripMenuItem.Size = New System.Drawing.Size(194, 30)
        Me.AlertDeStockToolStripMenuItem.Text = "Alert de Stock"
        '
        'FournisseursToolStripMenuItem
        '
        Me.FournisseursToolStripMenuItem.Name = "FournisseursToolStripMenuItem"
        Me.FournisseursToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.FournisseursToolStripMenuItem.Text = "Fournisseurs"
        '
        'ClientToolStripMenuItem
        '
        Me.ClientToolStripMenuItem.Name = "ClientToolStripMenuItem"
        Me.ClientToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.ClientToolStripMenuItem.Text = "Client"
        '
        'PromotionsToolStripMenuItem
        '
        Me.PromotionsToolStripMenuItem.Name = "PromotionsToolStripMenuItem"
        Me.PromotionsToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.PromotionsToolStripMenuItem.Text = "Promotions"
        '
        'OperationToolStripMenuItem
        '
        Me.OperationToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.InterventionsToolStripMenuItem, Me.VoituresToolStripMenuItem, Me.VentesToolStripMenuItem})
        Me.OperationToolStripMenuItem.Name = "OperationToolStripMenuItem"
        Me.OperationToolStripMenuItem.Size = New System.Drawing.Size(104, 29)
        Me.OperationToolStripMenuItem.Text = "Operation"
        '
        'InterventionsToolStripMenuItem
        '
        Me.InterventionsToolStripMenuItem.Name = "InterventionsToolStripMenuItem"
        Me.InterventionsToolStripMenuItem.Size = New System.Drawing.Size(187, 30)
        Me.InterventionsToolStripMenuItem.Text = "Interventions"
        '
        'VoituresToolStripMenuItem
        '
        Me.VoituresToolStripMenuItem.Name = "VoituresToolStripMenuItem"
        Me.VoituresToolStripMenuItem.Size = New System.Drawing.Size(187, 30)
        Me.VoituresToolStripMenuItem.Text = "Voitures"
        '
        'VentesToolStripMenuItem
        '
        Me.VentesToolStripMenuItem.Name = "VentesToolStripMenuItem"
        Me.VentesToolStripMenuItem.Size = New System.Drawing.Size(187, 30)
        Me.VentesToolStripMenuItem.Text = "Ventes"
        '
        'ConsultationToolStripMenuItem
        '
        Me.ConsultationToolStripMenuItem.Name = "ConsultationToolStripMenuItem"
        Me.ConsultationToolStripMenuItem.Size = New System.Drawing.Size(124, 29)
        Me.ConsultationToolStripMenuItem.Text = "Consultation"
        '
        'StatistiquesToolStripMenuItem
        '
        Me.StatistiquesToolStripMenuItem.Name = "StatistiquesToolStripMenuItem"
        Me.StatistiquesToolStripMenuItem.Size = New System.Drawing.Size(114, 29)
        Me.StatistiquesToolStripMenuItem.Text = "Statistiques"
        '
        'ParametresToolStripMenuItem
        '
        Me.ParametresToolStripMenuItem.Name = "ParametresToolStripMenuItem"
        Me.ParametresToolStripMenuItem.Size = New System.Drawing.Size(111, 29)
        Me.ParametresToolStripMenuItem.Text = "Parametres"
        '
        'AideToolStripMenuItem
        '
        Me.AideToolStripMenuItem.Name = "AideToolStripMenuItem"
        Me.AideToolStripMenuItem.Size = New System.Drawing.Size(60, 29)
        Me.AideToolStripMenuItem.Text = "Aide"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(281, 72)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(462, 253)
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(452, 704)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(121, 20)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "NETTOCAR 1.0"
        '
        'Panel1
        '
        Me.Panel1.Location = New System.Drawing.Point(415, 567)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(200, 100)
        Me.Panel1.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(484, 757)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 20)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Label2"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(484, 811)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(57, 20)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Label2"
        '
        'lblVentesToday
        '
        Me.lblVentesToday.AutoSize = True
        Me.lblVentesToday.Location = New System.Drawing.Point(277, 888)
        Me.lblVentesToday.Name = "lblVentesToday"
        Me.lblVentesToday.Size = New System.Drawing.Size(57, 20)
        Me.lblVentesToday.TabIndex = 6
        Me.lblVentesToday.Text = "Label2"
        '
        'lblCAToday
        '
        Me.lblCAToday.AutoSize = True
        Me.lblCAToday.Location = New System.Drawing.Point(392, 888)
        Me.lblCAToday.Name = "lblCAToday"
        Me.lblCAToday.Size = New System.Drawing.Size(57, 20)
        Me.lblCAToday.TabIndex = 7
        Me.lblCAToday.Text = "Label5"
        '
        'lblStockAlerts
        '
        Me.lblStockAlerts.AutoSize = True
        Me.lblStockAlerts.Location = New System.Drawing.Point(530, 888)
        Me.lblStockAlerts.Name = "lblStockAlerts"
        Me.lblStockAlerts.Size = New System.Drawing.Size(57, 20)
        Me.lblStockAlerts.TabIndex = 8
        Me.lblStockAlerts.Text = "Label6"
        '
        'lblInterventionsAttente
        '
        Me.lblInterventionsAttente.AutoSize = True
        Me.lblInterventionsAttente.Location = New System.Drawing.Point(674, 888)
        Me.lblInterventionsAttente.Name = "lblInterventionsAttente"
        Me.lblInterventionsAttente.Size = New System.Drawing.Size(57, 20)
        Me.lblInterventionsAttente.TabIndex = 9
        Me.lblInterventionsAttente.Text = "Label7"
        '
        'AbonnementToolStripMenuItem
        '
        Me.AbonnementToolStripMenuItem.Name = "AbonnementToolStripMenuItem"
        Me.AbonnementToolStripMenuItem.Size = New System.Drawing.Size(217, 30)
        Me.AbonnementToolStripMenuItem.Text = "Abonnement"
        '
        'FormAcceuil
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1053, 982)
        Me.Controls.Add(Me.lblInterventionsAttente)
        Me.Controls.Add(Me.lblStockAlerts)
        Me.Controls.Add(Me.lblCAToday)
        Me.Controls.Add(Me.lblVentesToday)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "FormAcceuil"
        Me.Text = "FormAcceuil"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MenuStrip1 As System.Windows.Forms.MenuStrip
    Friend WithEvents MenuToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents QuitterToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents GestionToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AgencesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ServicesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ProduitsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents EmployesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents OperationToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ConsultationToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents StatistiquesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ParametresToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents AideToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GestionDeStockToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents AlertDeStockToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents FournisseursToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents ClientToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents InterventionsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VoituresToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents VentesToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents PromotionsToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lblVentesToday As System.Windows.Forms.Label
    Friend WithEvents lblCAToday As System.Windows.Forms.Label
    Friend WithEvents lblStockAlerts As System.Windows.Forms.Label
    Friend WithEvents lblInterventionsAttente As System.Windows.Forms.Label
    Friend WithEvents AbonnementToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
End Class
