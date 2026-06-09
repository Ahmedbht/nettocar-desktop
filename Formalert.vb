Public Class FormAlerte
    Private Sub FormAlerte_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.Width = 400
        Me.Height = 320
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Text = "Alerte Stock"

        Label1.Text = "⚠️"
        Label1.Font = New Font("Segoe UI", 40, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(255, 80, 80)
        Label1.AutoSize = True
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = 20

        Label2.Text = "STOCK FAIBLE !"
        Label2.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(255, 80, 80)
        Label2.AutoSize = True
        Label2.Left = (Me.Width - Label2.Width) / 2
        Label2.Top = Label1.Top + Label1.Height + 10

        Label3.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        Label3.ForeColor = Color.FromArgb(210, 215, 235)
        Label3.AutoSize = True
        Label3.Left = (Me.Width - Label3.Width) / 2
        Label3.Top = Label2.Top + Label2.Height + 15

        Label4.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label4.ForeColor = Color.FromArgb(255, 140, 0)
        Label4.AutoSize = True
        Label4.Left = (Me.Width - Label4.Width) / 2
        Label4.Top = Label3.Top + Label3.Height + 10

        Label5.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Label5.ForeColor = Color.FromArgb(180, 180, 200)
        Label5.AutoSize = True
        Label5.Left = (Me.Width - Label5.Width) / 2
        Label5.Top = Label4.Top + Label4.Height + 8

        Button1.Text = "OK"
        Button1.Width = 120
        Button1.Height = 38
        Button1.Left = (Me.Width - Button1.Width) / 2
        Button1.Top = Label5.Top + Label5.Height + 20
        Button1.BackColor = Color.FromArgb(255, 80, 80)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
End Class