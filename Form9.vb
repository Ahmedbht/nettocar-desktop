Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form9

    Private Sub Form9_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DE STOCK"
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
            Button1.BackColor = Color.FromArgb(40, 50, 90)
            Button1.ForeColor = Color.White
            Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            Button1.FlatStyle = FlatStyle.Flat
            Button1.FlatAppearance.BorderSize = 0
        End With
        afficher()
    End Sub

    Public Sub afficher()
        connction()
        requete = "select e.idmouvement, e.idproduit, p.nomproduit, e.typemouvement, e.quantite, e.datemouvement from entreestock e, produit p where e.idproduit = p.idproduit union all select s.idmouvement, s.idproduit, p.nomproduit, s.typemouvement, s.quantite, s.datemouvement from sortiestock s, produit p where s.idproduit = p.idproduit order by datemouvement desc"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de mouvements : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip1.Height + Label1.Height + 10
    End Sub

    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        Form10.idmouvement.Text = DataGridView1.Rows(i).Cells(0).Value
        Form10.ancienID.Text = DataGridView1.Rows(i).Cells(0).Value
        Form10.idproduit.Text = DataGridView1.Rows(i).Cells(1).Value
        Form10.typemouvement.Text = DataGridView1.Rows(i).Cells(2).Value
        Form10.quantite.Text = DataGridView1.Rows(i).Cells(3).Value
        Form10.datemouvement.Text = DataGridView1.Rows(i).Cells(4).Value
        Form10.Button1.Text = "Enregistrer"
        Form10.ShowDialog()
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        connction()
        Dim da1 As New OleDbDataAdapter("select max(idmouvement) from entreestock", con)
        Dim dt1 As New DataTable
        da1.Fill(dt1)
        Dim maxEntree As Integer = 0
        If Not IsDBNull(dt1.Rows(0)(0)) Then maxEntree = CInt(dt1.Rows(0)(0))

        Dim da2 As New OleDbDataAdapter("select max(idmouvement) from sortiestock", con)
        Dim dt2 As New DataTable
        da2.Fill(dt2)
        Dim maxSortie As Integer = 0
        If Not IsDBNull(dt2.Rows(0)(0)) Then maxSortie = CInt(dt2.Rows(0)(0))

        con.Close()
        Form10.idmouvement.Text = (Math.Max(maxEntree, maxSortie) + 1).ToString()
        Form10.Button1.Text = "Ajouter"
        Form10.ShowDialog()
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer
        i = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("veuillez sélectionner un mouvement", vbInformation, "Message")
        Else
            Dim idselected As String = DataGridView1.Rows(i).Cells(0).Value
            Dim typeselected As String = DataGridView1.Rows(i).Cells(3).Value
            Dim rep As MsgBoxResult
            rep = MsgBox("ETES VOUS SUR?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Message de confirmation")
            If rep = vbYes Then
                connction()
                If typeselected = "Entrée" Then
                    requete = "delete from entreestock where idmouvement = " & idselected
                Else
                    requete = "delete from sortiestock where idmouvement = " & idselected
                End If
                cmdsql()
                cmd.ExecuteNonQuery()
                con.Close()
                afficher()
            End If
        End If
    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton4.Click
        Dim sac As String
        sac = InputBox("Entrez le type à chercher (Entrée/Sortie)", "Recherche", "info")
        connction()
        requete = "select idmouvement, idproduit, typemouvement, quantite, datemouvement from entreestock where typemouvement like '%" & sac & "%' union all select idmouvement, idproduit, typemouvement, quantite, datemouvement from sortiestock where typemouvement like '%" & sac & "%'"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de mouvements : " & DataGridView1.Rows.Count.ToString()
    End Sub

    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton5.Click
        afficher()
    End Sub

    Private Sub ToolStripButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton6.Click
        Me.Close()
    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontTitre As New Font("Segoe UI", 18, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 11, FontStyle.Bold)
        Dim fontCell As New Font("Segoe UI", 10)
        Dim fontFooter As New Font("Segoe UI", 9, FontStyle.Italic)
        Dim margeGauche As Integer = 60
        Dim y As Integer = 60
        Dim largeurTable As Integer = 700
        Dim hauteurLigne As Integer = 30
        Dim header As New SolidBrush(Color.FromArgb(22, 22, 22))
        Dim blanc As New SolidBrush(Color.White)
        Dim noir As New SolidBrush(Color.Black)
        Dim ligneAlt As New SolidBrush(Color.FromArgb(235, 235, 235))
        e.Graphics.DrawString("NETTOCAR - GESTION DE STOCK", fontTitre, noir, margeGauche + 150, y)
        y += 50
        e.Graphics.FillRectangle(header, margeGauche, y, largeurTable, hauteurLigne)
        e.Graphics.DrawString("ID", fontHeader, blanc, margeGauche + 10, y + 5)
        e.Graphics.DrawString("ID PRODUIT", fontHeader, blanc, margeGauche + 60, y + 5)
        e.Graphics.DrawString("TYPE", fontHeader, blanc, margeGauche + 180, y + 5)
        e.Graphics.DrawString("QUANTITE", fontHeader, blanc, margeGauche + 300, y + 5)
        e.Graphics.DrawString("DATE", fontHeader, blanc, margeGauche + 430, y + 5)
        y += hauteurLigne
        For i = 0 To DataGridView1.Rows.Count - 1
            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(ligneAlt, margeGauche, y, largeurTable, hauteurLigne)
            End If
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(0).Value.ToString(), fontCell, noir, margeGauche + 10, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(1).Value.ToString(), fontCell, noir, margeGauche + 60, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(2).Value.ToString(), fontCell, noir, margeGauche + 180, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(3).Value.ToString(), fontCell, noir, margeGauche + 300, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(4).Value.ToString(), fontCell, noir, margeGauche + 430, y + 5)
            y += hauteurLigne
        Next
        e.Graphics.DrawString("Imprimé le : " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fontFooter, noir, margeGauche, 1050)
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click
        DirectCast(PrintPreviewDialog1, Form).WindowState = FormWindowState.Maximized
        PrintDocument1.DefaultPageSettings.Landscape = False
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Form7.ShowDialog()
    End Sub
End Class