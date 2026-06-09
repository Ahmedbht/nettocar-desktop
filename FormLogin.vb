Public Class FormLogin
    Private Sub FormLogin_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - LOGIN"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 450
        Me.Height = 400
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        Me.FormBorderStyle = FormBorderStyle.FixedDialog

        Label1.Text = "NETTOCAR 1.0"
        Label1.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(255, 140, 0)
        Label1.AutoSize = True
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = 30

        Label2.Text = "Nom d'utilisateur"
        Label2.ForeColor = Color.White
        Label2.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label2.AutoSize = True
        Label2.Left = 60
        Label2.Top = 110

        Label3.Text = "Mot de passe"
        Label3.ForeColor = Color.White
        Label3.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label3.AutoSize = True
        Label3.Left = 60
        Label3.Top = 175

        txtUsername.Left = 60
        txtUsername.Top = 133
        txtUsername.Width = 310
        txtUsername.Height = 30
        txtUsername.BackColor = Color.FromArgb(40, 50, 90)
        txtUsername.ForeColor = Color.White
        txtUsername.Font = New Font("Segoe UI", 10)
        txtUsername.BorderStyle = BorderStyle.FixedSingle

        txtPassword.Left = 60
        txtPassword.Top = 198
        txtPassword.Width = 310
        txtPassword.Height = 30
        txtPassword.BackColor = Color.FromArgb(40, 50, 90)
        txtPassword.ForeColor = Color.White
        txtPassword.Font = New Font("Segoe UI", 10)
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.PasswordChar = "*"

        btnLogin.Text = "Se connecter"
        btnLogin.Left = 60
        btnLogin.Top = 260
        btnLogin.Width = 310
        btnLogin.Height = 40
        btnLogin.BackColor = Color.FromArgb(255, 140, 0)
        btnLogin.ForeColor = Color.White
        btnLogin.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0

        btnQuitter.Text = "Quitter"
        btnQuitter.Left = 60
        btnQuitter.Top = 310
        btnQuitter.Width = 310
        btnQuitter.Height = 35
        btnQuitter.BackColor = Color.FromArgb(20, 25, 50)
        btnQuitter.ForeColor = Color.FromArgb(180, 180, 200)
        btnQuitter.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        btnQuitter.FlatStyle = FlatStyle.Flat
        btnQuitter.FlatAppearance.BorderSize = 0
    End Sub

    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "ahmed" And txtPassword.Text = "ahmed123" Then
            Me.Hide()
            FormAcceuil.ShowDialog()
            Me.Close()
        ElseIf txtUsername.Text = "" Or txtPassword.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
        Else
            MsgBox("Nom d'utilisateur ou mot de passe incorrect !", vbExclamation, "Erreur")
            txtPassword.Text = ""
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnQuitter_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnQuitter.Click
        Application.Exit()
    End Sub

    Private Sub txtPassword_KeyPress(ByVal sender As Object, ByVal e As KeyPressEventArgs) Handles txtPassword.KeyPress
        If e.KeyChar = Chr(13) Then
            btnLogin_Click(sender, e)
        End If
    End Sub
End Class