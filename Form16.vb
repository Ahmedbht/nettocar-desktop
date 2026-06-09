Imports System.Data.OleDb

Public Class Form16
    Public isEditing As Boolean = False
    Public idclientVal As Integer = 0
    Public idagenceVal As Integer = 0
    Public idserviceVal As String = ""
    Public idemployeVal As Integer = 0
    Public dateVal As String = ""
    Public statutVal As String = ""
    Public obsVal As String = ""
    Public photoVal As String = ""
    Public idinterventionVal As String = ""
    Public ancienIDVal As String = ""

    Private Sub Form16_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES INTERVENTIONS"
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
        idintervention.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White
        Label7.ForeColor = Color.White
        Label8.ForeColor = Color.White

        statut.Items.Clear()
        statut.Items.Add("En attente")
        statut.Items.Add("En cours")
        statut.Items.Add("Terminé")
        statut.SelectedIndex = 0

        connction()
        Dim daClient As New OleDbDataAdapter("select idclient, nomclient from client", con)
        Dim dtClient As New DataTable
        daClient.Fill(dtClient)
        con.Close()
        idclient.DataSource = dtClient
        idclient.DisplayMember = "nomclient"
        idclient.ValueMember = "idclient"

        connction()
        Dim daAgence As New OleDbDataAdapter("select idagence, nomagence from agence", con)
        Dim dtAgence As New DataTable
        daAgence.Fill(dtAgence)
        con.Close()
        idagence.DataSource = dtAgence
        idagence.DisplayMember = "nomagence"
        idagence.ValueMember = "idagence"

        connction()
        Dim daService As New OleDbDataAdapter("select idservice, nomservice from service", con)
        Dim dtService As New DataTable
        daService.Fill(dtService)
        con.Close()
        idservice.DataSource = dtService
        idservice.DisplayMember = "nomservice"
        idservice.ValueMember = "idservice"

        connction()
        Dim daEmploye As New OleDbDataAdapter("select idEmploye, nom from employe", con)
        Dim dtEmploye As New DataTable
        daEmploye.Fill(dtEmploye)
        con.Close()
        idemploye.DataSource = dtEmploye
        idemploye.DisplayMember = "nom"
        idemploye.ValueMember = "idEmploye"
    End Sub

    Private Sub Form16_Shown(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Shown
        If isEditing Then
            idintervention.Text = idinterventionVal
            ancienID.Text = ancienIDVal
            Try : idclient.SelectedValue = idclientVal : Catch : End Try
            Try : idagence.SelectedValue = idagenceVal : Catch : End Try
            Try : idservice.SelectedValue = idserviceVal : Catch : End Try
            Try : idemploye.SelectedValue = idemployeVal : Catch : End Try
            dateintervention.Text = dateVal
            statut.Text = statutVal
            observations.Text = obsVal
            If photoVal <> "" Then
                photo.ImageLocation = photoVal
                photo.SizeMode = PictureBoxSizeMode.StretchImage
            End If
        End If
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idintervention.GotFocus, dateintervention.GotFocus, observations.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idintervention.LostFocus, dateintervention.LostFocus, observations.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If dateintervention.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If

        Dim photoPath As String = ""
        If photo.ImageLocation IsNot Nothing Then
            photoPath = photo.ImageLocation
        End If

        Dim dateFormat As Date
        Try
            dateFormat = DateTime.ParseExact(dateintervention.Text, "dd/MM/yyyy", Nothing)
        Catch
            MsgBox("Format de date invalide ! Utilisez dd/MM/yyyy ex: 18/04/2026", vbExclamation, "Erreur date")
            Exit Sub
        End Try

        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into intervention values(" & idintervention.Text & "," & idclient.SelectedValue & "," & idagence.SelectedValue & ",'" & idservice.SelectedValue & "'," & idemploye.SelectedValue & ",#" & Format(dateFormat, "MM/dd/yyyy") & "#,'" & statut.Text & "','" & observations.Text & "','" & photoPath & "')"
        Else
            requete = "update intervention set idclient=" & idclient.SelectedValue &
                      ", idagence=" & idagence.SelectedValue &
                      ", idservice='" & idservice.SelectedValue & "'" &
                      ", idemploye=" & idemploye.SelectedValue &
                      ", dateintervention=#" & Format(dateFormat, "MM/dd/yyyy") & "#" &
                      ", statut='" & statut.Text & "'" &
                      ", observations='" & observations.Text & "'" &
                      ", photo='" & photoPath & "'" &
                      " where idintervention=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form15.afficher()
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