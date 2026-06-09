Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form11
    Private Sub Form11_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' ==============================
        ' CONFIGURATION FORM
        ' ==============================
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DES FOURNISSEURS"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 1200
        Me.Height = 650
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()

        ' Titre
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = ToolStrip1.Height + 20
        Label1.ForeColor = Color.White

        ' ==============================
        ' TOOLSTRIP STYLE DARK
        ' ==============================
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

        ' ==============================
        ' DATAGRIDVIEW STYLE DARK
        ' ==============================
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


    ' ==============================
    ' AFFICHAGE DONNEES
    ' ==============================
    Public Sub afficher()
        connction()
        requete = "SELECT * FROM fournisseur"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()

        nombre.Text = "Nombre de fournisseurs : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip1.Height + Label1.Height + 10
    End Sub


    ' ==============================
    ' DOUBLE CLICK - MODIFICATION
    ' ==============================
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex

        ' Adapter selon les contrôles de votre Form12 (formulaire ajout/modif fournisseur)
        Form12.ancienID.Text = DataGridView1.Rows(i).Cells(0).Value
        Form12.idfournisseur.Text = DataGridView1.Rows(i).Cells(0).Value
        Form12.nom.Text = DataGridView1.Rows(i).Cells(1).Value
        Form12.prenom.Text = DataGridView1.Rows(i).Cells(2).Value
        Form12.raison_sociale.Text = DataGridView1.Rows(i).Cells(3).Value
        Form12.adresse.Text = DataGridView1.Rows(i).Cells(4).Value
        Form12.ville.Text = DataGridView1.Rows(i).Cells(5).Value
        Form12.pays.Text = DataGridView1.Rows(i).Cells(6).Value
        Form12.telephone.Text = DataGridView1.Rows(i).Cells(7).Value
        Form12.email.Text = DataGridView1.Rows(i).Cells(8).Value
        Form12.interlocuteur.Text = DataGridView1.Rows(i).Cells(9).Value
        Form12.tel_interlocuteur.Text = DataGridView1.Rows(i).Cells(10).Value
        Form12.Button1.Text = "Enregistrer"
        Form12.ShowDialog()
    End Sub


    ' ==============================
    ' IMPRESSION STYLE BLEU
    ' ==============================
    Private Sub PrintDocument1_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PrintDocument1.PrintPage

        Dim fontTitre As New Font("Segoe UI", 18, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 9, FontStyle.Bold)
        Dim fontCell As New Font("Segoe UI", 8)
        Dim fontFooter As New Font("Segoe UI", 9, FontStyle.Italic)

        Dim margeGauche As Integer = 40
        Dim y As Integer = 60
        Dim largeurTable As Integer = 740
        Dim hauteurLigne As Integer = 28

        Dim bleuHeader As New SolidBrush(Color.FromArgb(0, 90, 170))
        Dim blanc As New SolidBrush(Color.White)
        Dim noir As New SolidBrush(Color.Black)
        Dim bleuLigne As New SolidBrush(Color.FromArgb(230, 240, 255))

        ' --- Titre ---
        e.Graphics.DrawString("NETTOCAR - LISTE DES FOURNISSEURS", fontTitre, noir, margeGauche + 150, y)
        y += 50

        ' --- En-tête colonnes ---
        ' Largeurs : ID=40, Nom=80, Prénom=80, Raison=100, Adresse=100, Ville=70, Pays=60, Tél=70, Email=100, Interlocuteur=80, Tél Inter=60
        Dim colX() As Integer = {margeGauche, margeGauche + 40, margeGauche + 120, margeGauche + 200, margeGauche + 300, margeGauche + 400, margeGauche + 470, margeGauche + 530, margeGauche + 600, margeGauche + 700, margeGauche + 780}
        Dim colLib() As String = {"ID", "NOM", "PRENOM", "RAISON SOC.", "ADRESSE", "VILLE", "PAYS", "TEL", "EMAIL", "INTERLOCUT.", "TEL INT."}

        e.Graphics.FillRectangle(bleuHeader, margeGauche, y, largeurTable, hauteurLigne)
        For c As Integer = 0 To colLib.Length - 1
            e.Graphics.DrawString(colLib(c), fontHeader, blanc, colX(c) + 3, y + 7)
        Next
        y += hauteurLigne

        ' --- Lignes de données ---
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(bleuLigne, margeGauche, y, largeurTable, hauteurLigne)
            End If
            For c As Integer = 0 To 10
                Dim val As String = ""
                If DataGridView1.Rows(i).Cells(c).Value IsNot Nothing Then
                    val = DataGridView1.Rows(i).Cells(c).Value.ToString()
                End If
                e.Graphics.DrawString(val, fontCell, noir, colX(c) + 3, y + 7)
            Next
            y += hauteurLigne
        Next

        ' --- Pied de page ---
        e.Graphics.DrawString("Imprimé le : " & Date.Now.ToString("dd/MM/yyyy HH:mm"),
                              fontFooter, noir, margeGauche, 1050)
    End Sub


    ' ==============================
    ' BOUTONS TOOLSTRIP
    ' ==============================

    ' Fermer
    Private Sub ToolStripButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton6.Click
        Me.Close()
    End Sub

    ' Supprimer
    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner un fournisseur", vbInformation, "Message")
        Else
            Dim idSelected As String = DataGridView1.Rows(i).Cells(0).Value.ToString()
            Dim rep As MsgBoxResult = MsgBox("Êtes-vous sûr de vouloir supprimer ce fournisseur ?",
                                             MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
            If rep = vbYes Then
                requete = "DELETE FROM fournisseur WHERE id_fournisseur = " & idSelected
                connction()
                cmdsql()
                cmd.ExecuteNonQuery()
                con.Close()
                afficher()
            End If
        End If
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        connction()
        Dim da As New OleDbDataAdapter("select max(id_fournisseur) from fournisseur", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        Form12.idfournisseur.Text = (CInt(dt.Rows(0)(0)) + 1).ToString()
        Form12.Button1.Text = "Ajouter"
        Form12.ShowDialog()
        afficher()
    End Sub

    ' Rechercher
    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton4.Click
        Dim sac As String = InputBox("Entrez le fournisseur à chercher (nom ou raison sociale)", "Recherche", "")
        connction()
        requete = "SELECT * FROM fournisseur WHERE nom LIKE '%" & sac & "%' OR raison_sociale LIKE '%" & sac & "%'"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre de fournisseurs : " & DataGridView1.Rows.Count.ToString()
    End Sub

    ' Actualiser
    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton5.Click
        afficher()
    End Sub

    ' Aperçu impression
    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click
        DirectCast(PrintPreviewDialog1, Form).WindowState = FormWindowState.Maximized
        PrintDocument1.DefaultPageSettings.Landscape = True  ' Landscape recommandé (11 colonnes)
        PrintPreviewDialog1.ShowDialog()
    End Sub

End Class