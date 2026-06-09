Public Class FormAide
    Private Sub FormAide_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - AIDE"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 450
        Me.Height = 350
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        Label1.Text = "NETTOCAR 1.0"
        Label1.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(255, 140, 0)
        Label1.AutoSize = True
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = 30

        Label2.Text = "Version 1.0 - 2024"
        Label2.Font = New Font("Segoe UI", 10, FontStyle.Italic)
        Label2.ForeColor = Color.FromArgb(180, 180, 200)
        Label2.AutoSize = True
        Label2.Left = (Me.Width - Label2.Width) / 2
        Label2.Top = Label1.Top + Label1.Height + 10

        Label3.Text = "Système de Gestion des Agences de Nettoyage"
        Label3.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label3.ForeColor = Color.FromArgb(210, 215, 235)
        Label3.AutoSize = True
        Label3.Left = (Me.Width - Label3.Width) / 2
        Label3.Top = Label2.Top + Label2.Height + 20

        Label4.Text = "Développé par : BOUHTIT AHMED"
        Label4.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label4.ForeColor = Color.FromArgb(180, 180, 200)
        Label4.AutoSize = True
        Label4.Left = (Me.Width - Label4.Width) / 2
        Label4.Top = Label3.Top + Label3.Height + 10

        Button1.Text = "Fermer"
        Button1.Width = 120
        Button1.Height = 38
        Button1.Left = (Me.Width - Button1.Width) / 2
        Button1.Top = Label4.Top + Label4.Height + 30
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class