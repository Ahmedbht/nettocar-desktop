Imports System.Data.OleDb

Public Class Form14
    Private Sub Form14_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES CLIENTS"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        idclient.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White
        Label7.ForeColor = Color.White
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idclient.GotFocus, telephone.GotFocus, email.GotFocus, adresse.GotFocus, ville.GotFocus, dateinscription.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idclient.LostFocus, telephone.LostFocus, email.LostFocus, adresse.LostFocus, ville.LostFocus, dateinscription.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If nomclient.Text = "" Or telephone.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If
        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into client values(" & idclient.Text & ",'" & nomclient.Text & "','" & telephone.Text & "','" & email.Text & "','" & adresse.Text & "','" & ville.Text & "',#" & Format(CDate(dateinscription.Text), "MM/dd/yyyy") & "#)"
        Else
            requete = "update client set nom='" & nomclient.Text & "'" &
                      ", telephone='" & telephone.Text & "'" &
                      ", email='" & email.Text & "'" &
                      ", adresse='" & adresse.Text & "'" &
                      ", ville='" & ville.Text & "'" &
                      ", dateinscription=#" & Format(CDate(dateinscription.Text), "MM/dd/yyyy") & "#" &
                      " where idclient=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form13.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
End Class