Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form19
    Private Sub Form19_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DES VENTES"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 1200
        Me.Height = 650
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = ToolStrip1.Height + 20
        Label1.ForeColor = Color.White
        ToolStrip1.BackColor = Color.FromArgb(8, 12, 28)
        ToolStrip1.ForeColor = Color.FromArgb(180, 180, 200)
        ToolStrip1.GripStyle = ToolStripGripStyle.Hidden
        ToolStrip1.Padding = New Padding(5, 4, 0, 4)
        ToolStrip1.RenderMode = ToolStripRenderMode.Professional
        ToolStrip1.Renderer = New BlueToolStripRenderer()
        ToolStrip1.ImageScalingSize = New Size(24, 24)
        For Each item As ToolStripItem In ToolStrip1.Items
            item.ForeColor = Color.FromArgb(180, 180, 200)
            item.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            If TypeOf item Is ToolStripButton Then
                Dim btn As ToolStripButton = CType(item, ToolStripButton)
                btn.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText
                btn.TextImageRelation = TextImageRelation.ImageAboveText
            End If
        Next
        DataGridView1.Top = 120
        DataGridView1.Left = 30
        DataGridView1.Width = Me.Width - 60
        DataGridView1.Height = Me.Height - 180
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
        afficher()
    End Sub

    Public Sub afficher()
        connction()
        requete = "select v.idvente, c.nomclient as client, vo.immatriculation as voiture, s.nomservice as service, e.nom as employe, a.nomagence as agence, v.datevente, v.montant, v.remise from vente v, client c, voiture vo, service s, employe e, agence a where v.idclient = c.idclient and v.idvoiture = vo.idvoiture and v.idservice = s.idservice and v.idemploye = e.idEmploye and v.idagence = a.idagence"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de ventes : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip1.Height + Label1.Height + 10
    End Sub

    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        Form20.idvente.Text = DataGridView1.Rows(i).Cells(0).Value
        Form20.ancienID.Text = DataGridView1.Rows(i).Cells(0).Value
        Form20.idclient.Text = DataGridView1.Rows(i).Cells(1).Value
        Form20.idvoiture.Text = DataGridView1.Rows(i).Cells(2).Value
        Form20.idservice.Text = DataGridView1.Rows(i).Cells(3).Value
        Form20.idemploye.Text = DataGridView1.Rows(i).Cells(4).Value
        Form20.idagence.Text = DataGridView1.Rows(i).Cells(5).Value
        Form20.datevente.Text = DataGridView1.Rows(i).Cells(6).Value
        Form20.montant.Text = DataGridView1.Rows(i).Cells(7).Value
        Form20.remise.Text = DataGridView1.Rows(i).Cells(8).Value
        Form20.Button1.Text = "Enregistrer"
        Form20.ShowDialog()
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        connction()
        Dim da As New OleDbDataAdapter("select max(idvente) from vente", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        Dim maxID As Integer = 0
        If Not IsDBNull(dt.Rows(0)(0)) Then maxID = CInt(dt.Rows(0)(0))
        Form20.idvente.Text = (maxID + 1).ToString()
        Form20.Button1.Text = "Ajouter"
        Form20.ShowDialog()
        afficher()
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner une vente", vbInformation, "Message")
        Else
            Dim idSelected As String = DataGridView1.Rows(i).Cells(0).Value.ToString()
            Dim rep As MsgBoxResult = MsgBox("ETES VOUS SUR?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
            If rep = vbYes Then
                requete = "delete from vente where idvente = " & idSelected
                connction()
                cmdsql()
                cmd.ExecuteNonQuery()
                con.Close()
                afficher()
            End If
        End If
    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton4.Click
        Dim sac As String = InputBox("Entrez le client à chercher", "Recherche", "")
        connction()
        requete = "select v.idvente, c.nomclient as client, vo.immatriculation as voiture, s.nomservice as service, e.nom as employe, a.nomagence as agence, v.datevente, v.montant, v.remise from vente v, client c, voiture vo, service s, employe e, agence a where v.idclient = c.idclient and v.idvoiture = vo.idvoiture and v.idservice = s.idservice and v.idemploye = e.idEmploye and v.idagence = a.idagence and c.nomclient like '%" & sac & "%'"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de ventes : " & DataGridView1.Rows.Count.ToString()
    End Sub

    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton5.Click
        afficher()
    End Sub

    Private Sub ToolStripButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton6.Click
        Me.Close()
    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontTitre As New Font("Segoe UI", 16, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fontCell As New Font("Segoe UI", 8)
        Dim fontFooter As New Font("Segoe UI", 9, FontStyle.Italic)
        Dim margeGauche As Integer = 40
        Dim y As Integer = 60
        Dim largeurTable As Integer = 740
        Dim hauteurLigne As Integer = 28
        Dim header As New SolidBrush(Color.FromArgb(22, 22, 22))
        Dim blanc As New SolidBrush(Color.White)
        Dim noir As New SolidBrush(Color.Black)
        Dim ligneAlt As New SolidBrush(Color.FromArgb(235, 235, 235))
        connction()
        Dim daParam As New OleDbDataAdapter("select * from parametres", con)
        Dim dtParam As New DataTable
        daParam.Fill(dtParam)
        con.Close()
        Dim nomSociete As String = "NETTOCAR"
        Dim adresse As String = ""
        Dim telephone As String = ""
        If dtParam.Rows.Count > 0 Then
            nomSociete = dtParam.Rows(0)("nomSociete").ToString()
            adresse = dtParam.Rows(0)("adresse").ToString()
            telephone = dtParam.Rows(0)("telephone").ToString()
        End If
        e.Graphics.DrawString(nomSociete, New Font("Segoe UI", 14, FontStyle.Bold), noir, margeGauche, y)
        y += 25
        e.Graphics.DrawString(adresse & " - Tél: " & telephone, New Font("Segoe UI", 9), noir, margeGauche, y)
        y += 30
        e.Graphics.DrawString("NETTOCAR - LISTE DES VENTES", fontTitre, noir, margeGauche + 200, y)
        y += 50
        e.Graphics.FillRectangle(header, margeGauche, y, largeurTable, hauteurLigne)
        e.Graphics.DrawString("ID", fontHeader, blanc, margeGauche + 10, y + 5)
        e.Graphics.DrawString("CLIENT", fontHeader, blanc, margeGauche + 50, y + 5)
        e.Graphics.DrawString("VOITURE", fontHeader, blanc, margeGauche + 160, y + 5)
        e.Graphics.DrawString("SERVICE", fontHeader, blanc, margeGauche + 260, y + 5)
        e.Graphics.DrawString("DATE", fontHeader, blanc, margeGauche + 380, y + 5)
        e.Graphics.DrawString("MONTANT", fontHeader, blanc, margeGauche + 480, y + 5)
        e.Graphics.DrawString("REMISE", fontHeader, blanc, margeGauche + 580, y + 5)
        y += hauteurLigne
        For i = 0 To DataGridView1.Rows.Count - 1
            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(ligneAlt, margeGauche, y, largeurTable, hauteurLigne)
            End If
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(0).Value.ToString(), fontCell, noir, margeGauche + 10, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(1).Value.ToString(), fontCell, noir, margeGauche + 50, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(2).Value.ToString(), fontCell, noir, margeGauche + 160, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(3).Value.ToString(), fontCell, noir, margeGauche + 260, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(6).Value.ToString(), fontCell, noir, margeGauche + 380, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(7).Value.ToString(), fontCell, noir, margeGauche + 480, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(8).Value.ToString(), fontCell, noir, margeGauche + 580, y + 5)
            y += hauteurLigne
        Next
        e.Graphics.DrawString("Imprimé le : " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fontFooter, noir, margeGauche, 1050)
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click
        DirectCast(PrintPreviewDialog1, Form).WindowState = FormWindowState.Maximized
        PrintDocument1.DefaultPageSettings.Landscape = True
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub ToolStripButton7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton7.Click
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner une vente", vbInformation, "Message")
            Exit Sub
        End If

        connction()
        Dim daParam As New OleDbDataAdapter("select * from parametres", con)
        Dim dtParam As New DataTable
        daParam.Fill(dtParam)
        con.Close()

        Dim nomSociete As String = "NETTOCAR"
        Dim adresse As String = ""
        Dim telephone As String = ""
        Dim email As String = ""
        If dtParam.Rows.Count > 0 Then
            nomSociete = dtParam.Rows(0)("nomSociete").ToString()
            adresse = dtParam.Rows(0)("adresse").ToString()
            telephone = dtParam.Rows(0)("telephone").ToString()
            email = dtParam.Rows(0)("email").ToString()
        End If

        Dim idvente As String = DataGridView1.Rows(i).Cells(0).Value.ToString()
        connction()
        Dim daVente As New OleDbDataAdapter("select v.idvente, c.nomclient, vo.immatriculation, s.nomservice, e.nom as employe, a.nomagence, v.datevente, v.montant, v.remise from vente v, client c, voiture vo, service s, employe e, agence a where v.idclient = c.idclient and v.idvoiture = vo.idvoiture and v.idservice = s.idservice and v.idemploye = e.idEmploye and v.idagence = a.idagence and v.idvente = " & idvente, con)
        Dim dtVente As New DataTable
        daVente.Fill(dtVente)
        con.Close()

        If dtVente.Rows.Count = 0 Then
            MsgBox("Erreur lors de la récupération de la vente", vbExclamation, "Erreur")
            Exit Sub
        End If

        Dim row As DataRow = dtVente.Rows(0)
        Dim montant As Double = CDbl(row("montant"))
        Dim remise As Double = CDbl(row("remise"))
        Dim montantHT As Double = montant / (1 - remise / 100)


        Dim pd As New System.Drawing.Printing.PrintDocument()
        AddHandler pd.PrintPage, Sub(sender2, e2)
                                     Dim font As New Font("Courier New", 10)
                                     Dim fontBold As New Font("Courier New", 10, FontStyle.Bold)
                                     Dim fontTitle As New Font("Courier New", 14, FontStyle.Bold)
                                     Dim noir As New SolidBrush(Color.Black)
                                     Dim x As Integer = 80
                                     Dim y As Integer = 50


                                     e2.Graphics.DrawString("================================", font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("        " & nomSociete, fontTitle, noir, x, y) : y += 25
                                     e2.Graphics.DrawString("  " & adresse, font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("  Tel: " & telephone, font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("  Email: " & email, font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("================================", font, noir, x, y) : y += 20


                                     e2.Graphics.DrawString("FACTURE N° : " & row("idvente").ToString().PadLeft(4, "0"), fontBold, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Date : " & CDate(row("datevente")).ToString("dd/MM/yyyy"), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("--------------------------------", font, noir, x, y) : y += 20


                                     e2.Graphics.DrawString("Client    : " & row("nomclient").ToString(), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Voiture   : " & row("immatriculation").ToString(), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Service   : " & row("nomservice").ToString(), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Employé   : " & row("employe").ToString(), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Agence    : " & row("nomagence").ToString(), font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("--------------------------------", font, noir, x, y) : y += 20


                                     e2.Graphics.DrawString("Montant HT : " & montantHT.ToString("F2") & " DH", font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Remise     : " & remise.ToString() & "%", font, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("================================", fontBold, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("Montant TTC: " & montant.ToString("F2") & " DH", fontBold, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("================================", fontBold, noir, x, y) : y += 30


                                     e2.Graphics.DrawString("    Merci de votre visite!", fontBold, noir, x, y) : y += 20
                                     e2.Graphics.DrawString("================================", font, noir, x, y)
                                 End Sub

        Dim preview As New PrintPreviewDialog()
        preview.Document = pd
        preview.WindowState = FormWindowState.Maximized
        preview.ShowDialog()
    End Sub
End Class