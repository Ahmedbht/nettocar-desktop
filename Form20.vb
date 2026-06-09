Imports System.Data.OleDb

Public Class Form20
    Dim isLoading As Boolean = True

    Private Sub Form20_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        isLoading = True
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DES VENTES"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        idvente.ReadOnly = True
        remise.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        Label6.ForeColor = Color.White
        Label7.ForeColor = Color.White
        Label8.ForeColor = Color.White
        Label9.ForeColor = Color.White
        remise.Text = "0"

        connction()
        Dim daClient As New OleDbDataAdapter("select idclient, nomclient from client", con)
        Dim dtClient As New DataTable
        daClient.Fill(dtClient)
        con.Close()
        idclient.DataSource = dtClient
        idclient.DisplayMember = "nomclient"
        idclient.ValueMember = "idclient"

        connction()
        Dim daVoiture As New OleDbDataAdapter("select idvoiture, immatriculation from voiture", con)
        Dim dtVoiture As New DataTable
        daVoiture.Fill(dtVoiture)
        con.Close()
        idvoiture.DataSource = dtVoiture
        idvoiture.DisplayMember = "immatriculation"
        idvoiture.ValueMember = "idvoiture"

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

        connction()
        Dim daAgence As New OleDbDataAdapter("select idagence, nomagence from agence", con)
        Dim dtAgence As New DataTable
        daAgence.Fill(dtAgence)
        con.Close()
        idagence.DataSource = dtAgence
        idagence.DisplayMember = "nomagence"
        idagence.ValueMember = "idagence"

        isLoading = False
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idvente.GotFocus, montant.GotFocus, datevente.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idvente.LostFocus, montant.LostFocus, datevente.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub idclient_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs) Handles idclient.SelectedIndexChanged
        If isLoading Then Exit Sub
        If idclient.SelectedValue IsNot Nothing Then
            Try
                con.Close()
            Catch
            End Try
            checkPromotion()
            checkAbonnement()
        End If
    End Sub

    Private Sub checkPromotion()
        Try
            con.Close()
        Catch
        End Try
        Try
            connction()
            Dim daCount As New OleDbDataAdapter("select count(*) from vente where idclient = " & idclient.SelectedValue & " and month(datevente) = month(date()) and year(datevente) = year(date())", con)
            Dim dtCount As New DataTable
            daCount.Fill(dtCount)
            con.Close()
            Dim nbVisites As Integer = CInt(dtCount.Rows(0)(0))

            connction()
            Dim daPromo As New OleDbDataAdapter("select * from promotion where nbvisites = " & (nbVisites + 1), con)
            Dim dtPromo As New DataTable
            daPromo.Fill(dtPromo)
            con.Close()

            If dtPromo.Rows.Count > 0 Then
                Dim promoRemise As Integer = CInt(dtPromo.Rows(0)("remise"))
                remise.Text = promoRemise.ToString()
                MsgBox("🎉 Promotion appliquée ! " & dtPromo.Rows(0)("description").ToString() & vbNewLine & "Remise : " & promoRemise & "%", vbInformation, "Promotion")
            Else
                remise.Text = "0"
            End If
        Catch ex As Exception
            remise.Text = "0"
        End Try
    End Sub

    Private Sub checkAbonnement()
        Try
            con.Close()
        Catch
        End Try
        Try
            connction()
            Dim da As New OleDbDataAdapter("select * from abonnement where idclient = " & idclient.SelectedValue & " and statut = 'Actif' and datefin >= date()", con)
            Dim dt As New DataTable
            da.Fill(dt)
            con.Close()

            If dt.Rows.Count > 0 Then
                Dim type As String = dt.Rows(0)("typeabonnement").ToString()
                Dim nblavages As Integer = CInt(dt.Rows(0)("nblavages"))

                If nblavages = -1 Then
                    ' Illimité
                    montant.Text = "0"
                    remise.Text = "100"
                    montant.ReadOnly = True
                    MsgBox("✅ Abonnement " & type & " — Lavages illimités! Montant = 0 DH", vbInformation, "Abonnement Actif")
                ElseIf nblavages > 0 Then
                    ' Has remaining lavages
                    montant.Text = "0"
                    remise.Text = "100"
                    montant.ReadOnly = True
                    MsgBox("✅ Abonnement " & type & " — " & nblavages & " lavage(s) restant(s)! Montant = 0 DH", vbInformation, "Abonnement Actif")
                Else
                    ' Expired
                    montant.ReadOnly = False
                    MsgBox("⚠️ Abonnement " & type & " — Plus de lavages disponibles!", vbExclamation, "Abonnement Expiré")
                End If
            Else
                ' No abonnement
                montant.ReadOnly = False
            End If
        Catch ex As Exception
            montant.ReadOnly = False
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            con.Close()
        Catch
        End Try

        If montant.Text = "" Or datevente.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If

        Dim dateFormat As Date
        Try
            dateFormat = DateTime.ParseExact(datevente.Text, "dd/MM/yyyy", Nothing)
        Catch
            MsgBox("Format de date invalide ! Utilisez dd/MM/yyyy", vbExclamation, "Erreur date")
            Exit Sub
        End Try

        Dim montantFinal As Double = CDbl(montant.Text)
        Dim remisePct As Double = CDbl(remise.Text)
        If remisePct > 0 Then
            montantFinal = montantFinal - (montantFinal * remisePct / 100)
        End If

        connction()
        If Button1.Text = "Ajouter" Then
            requete = "insert into vente values(" & idvente.Text & "," & idclient.SelectedValue & "," & idvoiture.SelectedValue & ",'" & idservice.SelectedValue & "'," & idemploye.SelectedValue & "," & idagence.SelectedValue & ",#" & Format(dateFormat, "MM/dd/yyyy") & "#," & montantFinal & "," & remise.Text & ")"
        Else
            requete = "update vente set idclient=" & idclient.SelectedValue &
                      ", idvoiture=" & idvoiture.SelectedValue &
                      ", idservice='" & idservice.SelectedValue & "'" &
                      ", idemploye=" & idemploye.SelectedValue &
                      ", idagence=" & idagence.SelectedValue &
                      ", datevente=#" & Format(dateFormat, "MM/dd/yyyy") & "#" &
                      ", montant=" & montantFinal &
                      ", remise=" & remise.Text &
                      " where idvente=" & ancienID.Text
        End If
        cmdsql()
        Try
            cmd.ExecuteNonQuery()

            connction()
            Dim daAbo As New OleDbDataAdapter("select * from abonnement where idclient = " & idclient.SelectedValue & " and statut = 'Actif' and datefin >= date() and nblavages > 0", con)
            Dim dtAbo As New DataTable
            daAbo.Fill(dtAbo)
            If dtAbo.Rows.Count > 0 Then
                Dim idabo As Integer = CInt(dtAbo.Rows(0)("idabonnement"))
                Dim remaining As Integer = CInt(dtAbo.Rows(0)("nblavages")) - 1
                requete = "update abonnement set nblavages = nblavages - 1 where idabonnement = " & idabo
                cmdsql()
                cmd.ExecuteNonQuery()
                If remaining = 0 Then
                    requete = "update abonnement set statut = 'Expiré' where idabonnement = " & idabo
                    cmdsql()
                    cmd.ExecuteNonQuery()
                    MsgBox("⚠️ L'abonnement du client est maintenant expiré — Plus de lavages disponibles!", vbExclamation, "Abonnement Expiré")
                End If
            End If

            con.Close()
            Form19.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub
End Class