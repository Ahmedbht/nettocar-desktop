Imports System.Data.OleDb

Public Class Form12
    Private Sub Form12_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES FOURNISSEURS"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        idfournisseur.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White
        Label7.ForeColor = Color.White
        Label8.ForeColor = Color.White
        Label9.ForeColor = Color.White
        Label10.ForeColor = Color.White
        Label11.ForeColor = Color.White
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idfournisseur.GotFocus, nom.GotFocus, prenom.GotFocus, raison_sociale.GotFocus, adresse.GotFocus, ville.GotFocus, pays.GotFocus, telephone.GotFocus, email.GotFocus, interlocuteur.GotFocus, tel_interlocuteur.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idfournisseur.LostFocus, nom.LostFocus, prenom.LostFocus, raison_sociale.LostFocus, adresse.LostFocus, ville.LostFocus, pays.LostFocus, telephone.LostFocus, email.LostFocus, interlocuteur.LostFocus, tel_interlocuteur.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If nom.Text = "" Or telephone.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If
        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into fournisseur values(" & idfournisseur.Text & ",'" & nom.Text & "','" & prenom.Text & "','" & raison_sociale.Text & "','" & adresse.Text & "','" & ville.Text & "','" & pays.Text & "','" & telephone.Text & "','" & email.Text & "','" & interlocuteur.Text & "','" & tel_interlocuteur.Text & "')"
        Else
            requete = "update fournisseur set nom='" & nom.Text & "'" &
                      ", prenom='" & prenom.Text & "'" &
                      ", raison_sociale='" & raison_sociale.Text & "'" &
                      ", adresse='" & adresse.Text & "'" &
                      ", ville='" & ville.Text & "'" &
                      ", pays='" & pays.Text & "'" &
                      ", telephone='" & telephone.Text & "'" &
                      ", email='" & email.Text & "'" &
                      ", interlocuteur='" & interlocuteur.Text & "'" &
                      ", tel_interlocuteur='" & tel_interlocuteur.Text & "'" &
                      " where id_fournisseur=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form11.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
End Class