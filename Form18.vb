Imports System.Data.OleDb

Public Class Form18
    Private Sub Form18_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES VOITURES"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        Button2.BackColor = Color.FromArgb(40, 50, 90)
        Button2.ForeColor = Color.White
        Button2.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button2.FlatStyle = FlatStyle.Flat
        Button2.FlatAppearance.BorderSize = 0
        idvoiture.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White

        connction()
        Dim daClient As New OleDbDataAdapter("select idclient, nomclient from client", con)
        Dim dtClient As New DataTable
        daClient.Fill(dtClient)
        con.Close()
        idclient.DataSource = dtClient
        idclient.DisplayMember = "nomclient"
        idclient.ValueMember = "idclient"
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idvoiture.GotFocus, immatriculation.GotFocus, marque.GotFocus, modele.GotFocus, couleur.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idvoiture.LostFocus, immatriculation.LostFocus, marque.LostFocus, modele.LostFocus, couleur.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If immatriculation.Text = "" Or marque.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If

        Dim photoPath As String = ""
        If photo.ImageLocation IsNot Nothing Then
            photoPath = photo.ImageLocation
        End If

        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into voiture values(" & idvoiture.Text & "," & idclient.SelectedValue & ",'" & immatriculation.Text & "','" & marque.Text & "','" & modele.Text & "','" & couleur.Text & "','" & photoPath & "')"
        Else
            requete = "update voiture set idclient=" & idclient.SelectedValue &
                      ", immatriculation='" & immatriculation.Text & "'" &
                      ", marque='" & marque.Text & "'" &
                      ", modele='" & modele.Text & "'" &
                      ", couleur='" & couleur.Text & "'" &
                      ", photo='" & photoPath & "'" &
                      " where idvoiture=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form17.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim op As New OpenFileDialog
        op.Filter = "Images|*.jpg;*.png;*.bmp"
        If op.ShowDialog() = DialogResult.OK Then
            photo.SizeMode = PictureBoxSizeMode.StretchImage
            photo.ImageLocation = op.FileName
        End If
    End Sub
End Class