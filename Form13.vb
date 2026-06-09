Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form13
    Private Sub Form13_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DES CLIENTS"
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
        requete = "select * from client"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de clients : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip1.Height + Label1.Height + 10
    End Sub

    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        Form14.idclient.Text = DataGridView1.Rows(i).Cells(0).Value
        Form14.ancienID.Text = DataGridView1.Rows(i).Cells(0).Value
        Form14.nomclient.Text = DataGridView1.Rows(i).Cells(1).Value
        Form14.telephone.Text = DataGridView1.Rows(i).Cells(2).Value
        Form14.email.Text = DataGridView1.Rows(i).Cells(3).Value
        Form14.adresse.Text = DataGridView1.Rows(i).Cells(4).Value
        Form14.ville.Text = DataGridView1.Rows(i).Cells(5).Value
        Form14.dateinscription.Text = DataGridView1.Rows(i).Cells(6).Value
        Form14.Button1.Text = "Enregistrer"
        Form14.ShowDialog()
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        connction()
        Dim da As New OleDbDataAdapter("select max(idclient) from client", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        Form14.idclient.Text = (CInt(dt.Rows(0)(0)) + 1).ToString()
        Form14.Button1.Text = "Ajouter"
        Form14.ShowDialog()
        afficher()
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner un client", vbInformation, "Message")
        Else
            Dim idSelected As String = DataGridView1.Rows(i).Cells(0).Value.ToString()
            Dim rep As MsgBoxResult = MsgBox("ETES VOUS SUR?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
            If rep = vbYes Then
                requete = "delete from client where idclient = " & idSelected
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
        requete = "select * from client where nom like '%" & sac & "%'"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de clients : " & DataGridView1.Rows.Count.ToString()
    End Sub

    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton5.Click
        afficher()
    End Sub

    Private Sub ToolStripButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton6.Click
        Me.Close()
    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim fontTitre As New Font("Segoe UI", 18, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 10, FontStyle.Bold)
        Dim fontCell As New Font("Segoe UI", 9)
        Dim fontFooter As New Font("Segoe UI", 9, FontStyle.Italic)
        Dim margeGauche As Integer = 40
        Dim y As Integer = 60
        Dim largeurTable As Integer = 800
        Dim hauteurLigne As Integer = 28
        Dim header As New SolidBrush(Color.FromArgb(22, 22, 22))
        Dim blanc As New SolidBrush(Color.White)
        Dim noir As New SolidBrush(Color.Black)
        Dim ligneAlt As New SolidBrush(Color.FromArgb(235, 235, 235))

        ' Load company info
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

        ' Print company info at top
        e.Graphics.DrawString(nomSociete, New Font("Segoe UI", 14, FontStyle.Bold), noir, margeGauche, y)
        y += 25
        e.Graphics.DrawString(adresse & " - Tél: " & telephone, New Font("Segoe UI", 9), noir, margeGauche, y)
        y += 30

        e.Graphics.DrawString("NETTOCAR - LISTE DES CLIENTS", fontTitre, noir, margeGauche + 200, y)
        y += 50
        e.Graphics.FillRectangle(header, margeGauche, y, largeurTable, hauteurLigne)
        e.Graphics.DrawString("ID", fontHeader, blanc, margeGauche + 10, y + 5)
        e.Graphics.DrawString("NOM", fontHeader, blanc, margeGauche + 70, y + 5)
        e.Graphics.DrawString("TEL", fontHeader, blanc, margeGauche + 200, y + 5)
        e.Graphics.DrawString("EMAIL", fontHeader, blanc, margeGauche + 320, y + 5)
        e.Graphics.DrawString("ADRESSE", fontHeader, blanc, margeGauche + 470, y + 5)
        e.Graphics.DrawString("VILLE", fontHeader, blanc, margeGauche + 620, y + 5)
        e.Graphics.DrawString("DATE", fontHeader, blanc, margeGauche + 730, y + 5)
        y += hauteurLigne
        For i = 0 To DataGridView1.Rows.Count - 1
            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(ligneAlt, margeGauche, y, largeurTable, hauteurLigne)
            End If
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(0).Value.ToString(), fontCell, noir, margeGauche + 10, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(1).Value.ToString(), fontCell, noir, margeGauche + 60, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(2).Value.ToString(), fontCell, noir, margeGauche + 180, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(3).Value.ToString(), fontCell, noir, margeGauche + 280, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(4).Value.ToString(), fontCell, noir, margeGauche + 400, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(5).Value.ToString(), fontCell, noir, margeGauche + 540, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(6).Value.ToString(), fontCell, noir, margeGauche + 640, y + 5)
            y += hauteurLigne
        Next
        e.Graphics.DrawString("Imprimé le : " & Date.Now.ToString("dd/MM/yyyy HH:mm"), fontFooter, noir, margeGauche, 1050)
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click
        DirectCast(PrintPreviewDialog1, Form).WindowState = FormWindowState.Maximized
        PrintDocument1.DefaultPageSettings.Landscape = False
        PrintPreviewDialog1.ShowDialog()
    End Sub

End Class