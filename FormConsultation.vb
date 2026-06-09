Imports System.Data.OleDb

Public Class FormConsultation
    Private Sub FormConsultation_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - CONSULTATION"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 1200
        Me.Height = 650
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()

        ' ==============================
        ' CARDS STYLE
        ' ==============================
        Dim cards() As Label = {lblTotalVentes, lblTotalCA, lblTotalClients, lblTotalInterventions}
        For Each card As Label In cards
            card.BackColor = Color.FromArgb(20, 25, 50)
            card.ForeColor = Color.FromArgb(255, 140, 0)
            card.Font = New Font("Segoe UI", 14, FontStyle.Bold)
            card.TextAlign = ContentAlignment.MiddleCenter
            card.Height = 70
            card.Width = 250
        Next

        ' Position cards
        lblTotalVentes.Left = 30
        lblTotalVentes.Top = 20
        lblTotalCA.Left = 300
        lblTotalCA.Top = 20
        lblTotalClients.Left = 570
        lblTotalClients.Top = 20
        lblTotalInterventions.Left = 840
        lblTotalInterventions.Top = 20

        ' ==============================
        ' BUTTONS STYLE
        ' ==============================
        Dim buttons() As Button = {btnVentes, btnInterventions, btnChiffre}
        For Each btn As Button In buttons
            btn.BackColor = Color.FromArgb(40, 50, 90)
            btn.ForeColor = Color.White
            btn.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 0
            btn.Height = 38
            btn.Width = 200
            btn.Top = 110
        Next
        btnVentes.Left = 30
        btnInterventions.Left = 250
        btnChiffre.Left = 470

        ' ==============================
        ' DATAGRIDVIEW STYLE
        ' ==============================
        DataGridView1.Top = 165
        DataGridView1.Left = 30
        DataGridView1.Width = Me.Width - 60
        DataGridView1.Height = Me.Height - 230
        With DataGridView1
            .BorderStyle = BorderStyle.None
            .BackgroundColor = Color.FromArgb(13, 17, 35)
            .EnableHeadersVisualStyles = False
            .GridColor = Color.FromArgb(25, 32, 60)
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(8, 12, 28)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(255, 140, 0)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .ColumnHeadersHeight = 40
            .DefaultCellStyle.BackColor = Color.FromArgb(13, 17, 35)
            .DefaultCellStyle.ForeColor = Color.FromArgb(210, 215, 235)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(40, 50, 90)
            .DefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 140, 0)
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(18, 23, 45)
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        End With

        loadCards()
        loadVentesParClient()
    End Sub

    Private Sub loadCards()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select count(*) from vente", con)
            Dim dt As New DataTable
            da.Fill(dt)
            lblTotalVentes.Text = "🛒 " & dt.Rows(0)(0).ToString() & " Ventes"
            con.Close()

            connction()
            Dim da2 As New OleDbDataAdapter("select sum(montant) from vente", con)
            Dim dt2 As New DataTable
            da2.Fill(dt2)
            Dim total As String = "0"
            If Not IsDBNull(dt2.Rows(0)(0)) Then total = CDbl(dt2.Rows(0)(0)).ToString("F2")
            lblTotalCA.Text = "💰 " & total & " DH"
            con.Close()

            connction()
            Dim da3 As New OleDbDataAdapter("select count(*) from client", con)
            Dim dt3 As New DataTable
            da3.Fill(dt3)
            lblTotalClients.Text = "👥 " & dt3.Rows(0)(0).ToString() & " Clients"
            con.Close()

            connction()
            Dim da4 As New OleDbDataAdapter("select count(*) from intervention", con)
            Dim dt4 As New DataTable
            da4.Fill(dt4)
            lblTotalInterventions.Text = "🔧 " & dt4.Rows(0)(0).ToString() & " Interventions"
            con.Close()
        Catch ex As Exception
            MsgBox("Cards Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadVentesParClient()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select c.nomclient as Client, count(v.idvente) as NbVentes, sum(v.montant) as TotalMontant from vente v, client c where v.idclient = c.idclient group by c.nomclient order by count(v.idvente) desc", con)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt.DefaultView
            con.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadInterventionsParStatut()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select statut, count(*) as Nombre from intervention group by statut", con)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt.DefaultView
            con.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadChiffreAffaires()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select s.nomservice as Service, count(v.idvente) as NbVentes, sum(v.montant) as ChiffreAffaires from vente v, service s where v.idservice = s.idservice group by s.nomservice order by sum(v.montant) desc", con)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView1.DataSource = dt.DefaultView
            con.Close()
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub btnVentes_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnVentes.Click
        btnVentes.BackColor = Color.FromArgb(255, 140, 0)
        btnInterventions.BackColor = Color.FromArgb(40, 50, 90)
        btnChiffre.BackColor = Color.FromArgb(40, 50, 90)
        loadVentesParClient()
    End Sub

    Private Sub btnInterventions_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInterventions.Click
        btnVentes.BackColor = Color.FromArgb(40, 50, 90)
        btnInterventions.BackColor = Color.FromArgb(255, 140, 0)
        btnChiffre.BackColor = Color.FromArgb(40, 50, 90)
        loadInterventionsParStatut()
    End Sub

    Private Sub btnChiffre_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnChiffre.Click
        btnVentes.BackColor = Color.FromArgb(40, 50, 90)
        btnInterventions.BackColor = Color.FromArgb(40, 50, 90)
        btnChiffre.BackColor = Color.FromArgb(255, 140, 0)
        loadChiffreAffaires()
    End Sub
End Class