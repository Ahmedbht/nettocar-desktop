Imports System.Data.OleDb

Public Class Form24
    Private Sub Form24_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES ABONNEMENTS"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        idabonnement.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White
        Label7.ForeColor = Color.White
        Label9.ForeColor = Color.White
        typeabonnement.Items.Clear()
        typeabonnement.Items.Add("Mensuel")
        typeabonnement.Items.Add("VIP")
        typeabonnement.Items.Add("Annuel")
        typeabonnement.SelectedIndex = 0

        statut.Items.Clear()
        statut.Items.Add("Actif")
        statut.Items.Add("Expiré")
        statut.SelectedIndex = 0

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
        Handles idabonnement.GotFocus, prix.GotFocus, nblavages.GotFocus, datedebutt.GotFocus, datefin.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idabonnement.LostFocus, prix.LostFocus, nblavages.LostFocus, datedebutt.LostFocus, datefin.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If prix.Text = "" Or datedebutt.Text = "" Or datefin.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If

        Dim dDebut As Date
        Dim dFin As Date
        Try
            dDebut = DateTime.ParseExact(datedebutt.Text, "dd/MM/yyyy", Nothing)
            dFin = DateTime.ParseExact(datefin.Text, "dd/MM/yyyy", Nothing)
        Catch
            MsgBox("Format de date invalide ! Utilisez dd/MM/yyyy", vbExclamation, "Erreur date")
            Exit Sub
        End Try

        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into abonnement values(" & idabonnement.Text & "," & idclient.SelectedValue & ",'" & typeabonnement.Text & "'," & prix.Text & "," & nblavages.Text & ",#" & Format(dDebut, "MM/dd/yyyy") & "#,#" & Format(dFin, "MM/dd/yyyy") & "#,'" & statut.Text & "')"
        Else
            requete = "update abonnement set idclient=" & idclient.SelectedValue &
                      ", typeabonnement='" & typeabonnement.Text & "'" &
                      ", prix=" & prix.Text &
                      ", nblavages=" & nblavages.Text &
                      ", datedebutt=#" & Format(dDebut, "MM/dd/yyyy") & "#" &
                      ", datefin=#" & Format(dFin, "MM/dd/yyyy") & "#" &
                      ", statut='" & statut.Text & "'" &
                      " where idabonnement=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()
            con.Close()
            Form23.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
End Class