Public Class Form6
    Private Sub Form6_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
        Button2.BackColor = Color.FromArgb(40, 50, 90)
        Button2.ForeColor = Color.White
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
    End Sub
    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles adresse.GotFocus, salaire.GotFocus, telephone.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub
    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idEmploye.LostFocus, nom.LostFocus, adresse.LostFocus, salaire.LostFocus, telephone.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into employe values(" & idEmploye.Text & ",'" & nom.Text & "', '" & prenom.Text & "',#" & dateNaissance.Text & "#,'" & adresse.Text & "','" & telephone.Text & "#,'" & poste.Text & "'," & salaire.Text & ",'" & photo.ImageLocation & "')"
            InputBox("fg", "gg", requete)
        Else
            requete = "update employe set idEmploye='" & idEmploye.Text & "'" &
                      ", nom ='" & nom.Text & "'" &
                      ", prenom ='" & prenom.Text & "'" &
                      ", adresse='" & adresse.Text & "'" &
                      ", telephone ='" & telephone.Text & "'" &
                      ", dateEmbauche ='" & dateEmbauche.Text & "'" &
                      ", Poste ='" & poste.Text & "'" &
                       ", Salaire='" & salaire.Text & "'" &
                      ", Photo ='" & photo.ImageLocation & "'" &
                      " where idEmploye=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form5.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Le ID agence existe déjà", vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
    Private Sub Label7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label7.Click
    End Sub
    Private Sub Button2_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button2.Click
        Dim op As New OpenFileDialog
        op.Filter = "Images|*.jpg;*.png;*.bmp"
        If op.ShowDialog() = DialogResult.OK Then
            photo.SizeMode = PictureBoxSizeMode.StretchImage
            photo.ImageLocation = op.FileName
        End If
    End Sub
End Class