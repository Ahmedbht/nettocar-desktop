Public Class Form4
    Private Sub Form4_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR- GESTION DES SERVICES"""
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
    End Sub
    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idservice.GotFocus, nomservice.GotFocus, description.GotFocus, prix.GotFocus, duree.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub
    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idservice.LostFocus, nomservice.LostFocus, description.LostFocus, prix.LostFocus, duree.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into agence values('" & idservice.Text & "','" & nomservice.Text & "','" & description.Text & "','" & prix.Text & "','" & duree.Text & "')"
        Else
            requete = "update agence set idserice='" & idservice.Text & "'" &
                      ", nomaservice='" & nomservice.Text & "'" &
                      ", description='" & description.Text & "'" &
                      ", prix='" & prix.Text & "'" &
                      ", duree='" & duree.Text & "'" &
                      " where idservice=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form1.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Le ID agence existe déjà", vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
End Class