Public Class FormSplash
    Dim counter As Integer = 0

    Private Sub FormSplash_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Width = 500
        Me.Height = 350
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        Me.FormBorderStyle = FormBorderStyle.None

        PictureBox1.Width = 120
        PictureBox1.Height = 120
        PictureBox1.Left = (Me.Width - PictureBox1.Width) / 2
        PictureBox1.Top = 40
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.Image = Image.FromFile("logonettocar.png")

        Label1.Text = "NETTOCAR 1.0"
        Label1.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(255, 140, 0)
        Label1.AutoSize = True
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = PictureBox1.Top + PictureBox1.Height + 15

        Label2.Text = "Chargement..."
        Label2.Font = New Font("Segoe UI", 10, FontStyle.Italic)
        Label2.ForeColor = Color.FromArgb(180, 180, 200)
        Label2.AutoSize = True
        Label2.Left = (Me.Width - Label2.Width) / 2
        Label2.Top = Label1.Top + Label1.Height + 10

        ProgressBar1.Left = 50
        ProgressBar1.Top = Label2.Top + Label2.Height + 15
        ProgressBar1.Width = Me.Width - 100
        ProgressBar1.Height = 8
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = 100
        ProgressBar1.Value = 0
        ProgressBar1.Style = ProgressBarStyle.Continuous
        ProgressBar1.ForeColor = Color.FromArgb(255, 140, 0)

        Timer1.Interval = 50
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        counter += 2
        ProgressBar1.Value = counter

        If counter <= 30 Then
            Label2.Text = "Chargement des modules..."
        ElseIf counter <= 60 Then
            Label2.Text = "Connexion à la base de données..."
        ElseIf counter <= 90 Then
            Label2.Text = "Initialisation..."
        Else
            Label2.Text = "Prêt !"
        End If

        Label2.Left = (Me.Width - Label2.Width) / 2

        If counter >= 100 Then
            Timer1.Stop()
            Me.Hide()
            FormLogin.ShowDialog()
            Me.Close()
        End If
    End Sub
End Class