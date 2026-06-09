Imports System.Data.OleDb

Public Class FormAcceuil
    Private Sub FormAcceuil_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0"
        Me.Width = 1200
        Me.Height = 800
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()

        MenuStrip1.BackColor = Color.FromArgb(8, 12, 28)
        MenuStrip1.ForeColor = Color.FromArgb(180, 180, 200)
        MenuStrip1.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        For Each item As ToolStripMenuItem In MenuStrip1.Items
            item.ForeColor = Color.FromArgb(180, 180, 200)
            item.BackColor = Color.FromArgb(8, 12, 28)
        Next

        PictureBox1.Width = 400
        PictureBox1.Height = 400
        PictureBox1.Left = (Me.Width - PictureBox1.Width) / 2
        PictureBox1.Top = MenuStrip1.Height + 10
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.Image = Image.FromFile("logonettocar.png")

        Label1.Font = New Font("Segoe UI", 28, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(255, 140, 0)
        Label1.AutoSize = True
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = PictureBox1.Top + PictureBox1.Height + 10

        Panel1.Width = 400
        Panel1.Height = 3
        Panel1.BackColor = Color.FromArgb(255, 140, 0)
        Panel1.Left = (Me.Width - Panel1.Width) / 2
        Panel1.Top = Label1.Top + Label1.Height + 8

        Label3.Text = "Système de Gestion des Agences de Nettoyage"
        Label3.Font = New Font("Segoe UI", 12, FontStyle.Regular)
        Label3.ForeColor = Color.FromArgb(180, 180, 200)
        Label3.AutoSize = True
        Label3.Left = (Me.Width - Label3.Width) / 2
        Label3.Top = Panel1.Top + Panel1.Height + 8

        Label4.Text = "Version 1.0 - 2026"
        Label4.Font = New Font("Segoe UI", 9, FontStyle.Italic)
        Label4.ForeColor = Color.FromArgb(100, 105, 140)
        Label4.AutoSize = True
        Label4.Left = (Me.Width - Label4.Width) / 2
        Label4.Top = Label3.Top + Label3.Height + 5

        ' ==============================
        ' DASHBOARD CARDS
        ' ==============================
        Dim dashCards() As Label = {lblVentesToday, lblCAToday, lblStockAlerts, lblInterventionsAttente}
        For Each card As Label In dashCards
            card.BackColor = Color.FromArgb(20, 25, 50)
            card.ForeColor = Color.FromArgb(255, 140, 0)
            card.Font = New Font("Segoe UI", 11, FontStyle.Bold)
            card.TextAlign = ContentAlignment.MiddleCenter
            card.Height = 55
            card.Width = 240
            card.Cursor = Cursors.Hand
        Next

        lblVentesToday.Left = (Me.Width - (240 * 4 + 30 * 3)) / 2
        lblVentesToday.Top = Label4.Top + Label4.Height + 20
        lblCAToday.Left = lblVentesToday.Left + 270
        lblCAToday.Top = lblVentesToday.Top
        lblStockAlerts.Left = lblCAToday.Left + 270
        lblStockAlerts.Top = lblVentesToday.Top
        lblInterventionsAttente.Left = lblStockAlerts.Left + 270
        lblInterventionsAttente.Top = lblVentesToday.Top

        loadDashboard()
        showNotifications()
    End Sub

    Private Sub loadDashboard()
        Try
            connction()
            Dim da1 As New OleDbDataAdapter("select count(*) from vente where datevente = date()", con)
            Dim dt1 As New DataTable
            da1.Fill(dt1)
            lblVentesToday.Text = "🛒 " & dt1.Rows(0)(0).ToString() & " Ventes aujourd'hui"
            con.Close()

            connction()
            Dim da2 As New OleDbDataAdapter("select sum(montant) from vente where datevente = date()", con)
            Dim dt2 As New DataTable
            da2.Fill(dt2)
            Dim ca As String = "0"
            If Not IsDBNull(dt2.Rows(0)(0)) Then ca = CDbl(dt2.Rows(0)(0)).ToString("F2")
            lblCAToday.Text = "💰 " & ca & " DH"
            con.Close()

            connction()
            Dim da3 As New OleDbDataAdapter("select count(*) from produit where quantite <= seuilalerte", con)
            Dim dt3 As New DataTable
            da3.Fill(dt3)
            Dim nbAlerts As Integer = CInt(dt3.Rows(0)(0))
            lblStockAlerts.Text = "⚠️ " & nbAlerts & " Alerte(s) stock"
            If nbAlerts > 0 Then
                lblStockAlerts.ForeColor = Color.FromArgb(255, 80, 80)
            Else
                lblStockAlerts.ForeColor = Color.FromArgb(0, 201, 167)
            End If
            con.Close()

            connction()
            Dim da4 As New OleDbDataAdapter("select count(*) from intervention where statut = 'En attente'", con)
            Dim dt4 As New DataTable
            da4.Fill(dt4)
            lblInterventionsAttente.Text = "🔧 " & dt4.Rows(0)(0).ToString() & " En attente"
            con.Close()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub showNotifications()
        Try
            Dim messages As String = ""

            connction()
            Dim da1 As New OleDbDataAdapter("select count(*) from produit where quantite <= seuilalerte", con)
            Dim dt1 As New DataTable
            da1.Fill(dt1)
            con.Close()
            If CInt(dt1.Rows(0)(0)) > 0 Then
                messages &= "⚠️ " & dt1.Rows(0)(0).ToString() & " produit(s) en alerte stock!" & vbNewLine
            End If

            connction()
            Dim da2 As New OleDbDataAdapter("select count(*) from intervention where statut = 'En attente'", con)
            Dim dt2 As New DataTable
            da2.Fill(dt2)
            con.Close()
            If CInt(dt2.Rows(0)(0)) > 0 Then
                messages &= "🔧 " & dt2.Rows(0)(0).ToString() & " intervention(s) en attente!" & vbNewLine
            End If

            If messages <> "" Then
                MsgBox("📢 NOTIFICATIONS :" & vbNewLine & vbNewLine & messages, vbInformation, "Alertes")
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub AgencesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AgencesToolStripMenuItem.Click
        Form1.ShowDialog()
    End Sub

    Private Sub ServicesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ServicesToolStripMenuItem.Click
        Form3.ShowDialog()
    End Sub

    Private Sub ProduitsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProduitsToolStripMenuItem.Click
        Form7.ShowDialog()
    End Sub

    Private Sub EmployesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles EmployesToolStripMenuItem.Click
        Form5.ShowDialog()
    End Sub

    Private Sub GestionDeStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GestionDeStockToolStripMenuItem.Click
        Form9.ShowDialog()
    End Sub

    Private Sub AlertDeStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AlertDeStockToolStripMenuItem.Click
        connction()
        Form9.Show()
        Form9.DataGridView1.DataSource = Nothing
        Dim da As New OleDbDataAdapter("select idproduit, nomproduit, quantite, seuilalerte from produit where quantite <= seuilalerte", con)
        Dim dt As New DataTable
        da.Fill(dt)
        Form9.DataGridView1.DataSource = dt.DefaultView
        con.Close()
        If dt.Rows.Count = 0 Then
            Form9.nombre.Text = "Aucun produit en alerte ✅"
            Form9.nombre.ForeColor = Color.FromArgb(0, 201, 167)
        Else
            Form9.nombre.Text = "⚠️ " & dt.Rows.Count.ToString() & " produit(s) en alerte !"
            Form9.nombre.ForeColor = Color.FromArgb(255, 80, 80)
        End If
    End Sub

    Private Sub FournisseursToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles FournisseursToolStripMenuItem.Click
        Form11.ShowDialog()
    End Sub

    Private Sub ClientToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ClientToolStripMenuItem.Click
        Form13.ShowDialog()
    End Sub

    Private Sub ParametresToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ParametresToolStripMenuItem.Click
        FormParametres.ShowDialog()
    End Sub

    Private Sub AProposToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)
    End Sub

    Private Sub AideToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AideToolStripMenuItem.Click
        FormAide.ShowDialog()
    End Sub

    Private Sub InterventionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles InterventionsToolStripMenuItem.Click
        Form15.ShowDialog()
    End Sub

    Private Sub VoituresToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VoituresToolStripMenuItem.Click
        Form17.ShowDialog()
    End Sub

    Private Sub VentesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles VentesToolStripMenuItem.Click
        Form19.ShowDialog()
    End Sub

    Private Sub PromotionsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PromotionsToolStripMenuItem.Click
        Form21.ShowDialog()
    End Sub

    Private Sub ConsultationToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ConsultationToolStripMenuItem.Click
        FormConsultation.ShowDialog()
    End Sub

    Private Sub StatistiquesToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles StatistiquesToolStripMenuItem.Click
        FormStatistiques.ShowDialog()
    End Sub

    Private Sub QuitterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles QuitterToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub AbonnementToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles AbonnementToolStripMenuItem.Click
        Form23.ShowDialog()
    End Sub

    Private Sub EntreStockToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub
End Class