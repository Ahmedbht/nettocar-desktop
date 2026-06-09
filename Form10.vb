Imports System.Data.OleDb

Public Class Form10
    Private Sub Form10_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - GESTION DE STOCK"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Button1.BackColor = Color.FromArgb(255, 140, 0)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        idmouvement.ReadOnly = True
        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White
        label6.ForeColor = Color.White
        typemouvement.Items.Clear()
        typemouvement.Items.Add("Entrée")
        typemouvement.Items.Add("Sortie")
        typemouvement.SelectedIndex = 0

        connction()
        Dim da As New OleDbDataAdapter("select idproduit, (idproduit & ' -- ' & nomproduit) as produit from produit", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        idproduit.DataSource = dt
        idproduit.DisplayMember = "produit"
        idproduit.ValueMember = "idproduit"
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idmouvement.GotFocus, quantite.GotFocus, datemouvement.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles idmouvement.LostFocus, quantite.LostFocus, datemouvement.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If idproduit.SelectedValue Is Nothing Or quantite.Text = "" Or datemouvement.Text = "" Then
            MsgBox("Veuillez remplir tous les champs !", vbExclamation, "Message")
            Exit Sub
        End If
        connction()
        Try
            If typemouvement.Text = "Entrée" Then
                requete = "insert into entreestock values(" & idmouvement.Text & "," & idproduit.SelectedValue & ",'Entrée'," & quantite.Text & ",#" & Format(CDate(datemouvement.Text), "MM/dd/yyyy") & "#)"
                cmdsql()
                cmd.ExecuteNonQuery()
                requete = "update produit set quantite = quantite + " & quantite.Text & " where idproduit = " & idproduit.SelectedValue
                cmdsql()
                cmd.ExecuteNonQuery()
            Else
                requete = "insert into sortiestock values(" & idmouvement.Text & "," & idproduit.SelectedValue & ",'Sortie'," & quantite.Text & ",#" & Format(CDate(datemouvement.Text), "MM/dd/yyyy") & "#)"
                cmdsql()
                cmd.ExecuteNonQuery()
                requete = "update produit set quantite = quantite - " & quantite.Text & " where idproduit = " & idproduit.SelectedValue
                cmdsql()
                cmd.ExecuteNonQuery()

                ' CHECK SEUIL ALERTE
                requete = "select quantite, seuilalerte from produit where idproduit = " & idproduit.SelectedValue
                Dim daCheck As New OleDbDataAdapter(requete, con)
                Dim dtCheck As New DataTable
                daCheck.Fill(dtCheck)
                If dtCheck.Rows.Count > 0 Then
                    Dim newQuantite As Integer = CInt(dtCheck.Rows(0)("quantite"))
                    Dim seuil As Integer = CInt(dtCheck.Rows(0)("seuilalerte"))
                    If newQuantite <= seuil Then
                        ' GET PRODUCT NAME
                        Dim danom As New OleDbDataAdapter("select nomproduit from produit where idproduit = " & idproduit.SelectedValue, con)
                        Dim dtnom As New DataTable
                        danom.Fill(dtnom)
                        FormAlerte.Label3.Text = "Produit : " & dtnom.Rows(0)("nomproduit").ToString()
                        FormAlerte.Label4.Text = "Quantité restante : " & newQuantite.ToString()
                        FormAlerte.Label5.Text = "Seuil alerte : " & seuil.ToString()
                        FormAlerte.ShowDialog()
                    End If
                End If
            End If
            con.Close()
            Form9.afficher()
            Me.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub

    Private Sub label6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label6.Click
    End Sub
End Class