Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form5
    Private Sub Form5_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' ==============================
        ' CONFIGURATION FORM
        ' ==============================
         Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DES EMPLOYES""
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 1200
        Me.Height = 650
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()
        'titre
        Label1.Left = (Me.Width - Label1.Width) / 2
        Label1.Top = ToolStrip2.Height + 20
        Label1.ForeColor = Color.White
        ' ==============================
        ' TOOLSTRIP STYLE DARK
        ' ==============================
        ToolStrip2.BackColor = Color.FromArgb(8, 12, 28)
        ToolStrip2.ForeColor = Color.FromArgb(180, 180, 200)
        ToolStrip2.GripStyle = ToolStripGripStyle.Hidden
        ToolStrip2.Padding = New Padding(5, 4, 0, 4)
        ToolStrip2.RenderMode = ToolStripRenderMode.Professional
        ToolStrip2.Renderer = New BlueToolStripRenderer()
        ToolStrip2.ImageScalingSize = New Size(24, 24)
        For Each item As ToolStripItem In ToolStrip2.Items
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
        requete = "select * from employe"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()

        nombre.Text = "Nombre d'employe : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip2.Height + Label1.Height + 10
    End Sub


    ' ==============================
    ' DOUBLE CLICK MODIFICATION
    ' ==============================
    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick

        Dim i As Integer = DataGridView1.CurrentCell.RowIndex

        Form6.idEmploye.Text = DataGridView1.Rows(i).Cells(0).Value
        Form6.ancienID.Text = DataGridView1.Rows(i).Cells(0).Value
        Form6.idEmploye.Text = DataGridView1.Rows(i).Cells(1).Value
        Form6.nom.Text = DataGridView1.Rows(i).Cells(2).Value
        Form6.adresse.Text = DataGridView1.Rows(i).Cells(3).Value
        Form6.salaire.Text = DataGridView1.Rows(i).Cells(4).Value
        Form6.Button1.Text = "Enregistrer"
        Form6.ShowDialog()

    End Sub


    ' ==============================
    ' IMPRESSION STYLE BLEU
    ' ==============================
    Private Sub PrintDocument2_PrintPage(ByVal sender As Object, ByVal e As PrintPageEventArgs) Handles PrintDocument2.PrintPage

        Dim fontTitre As New Font("Segoe UI", 18, FontStyle.Bold)
        Dim fontHeader As New Font("Segoe UI", 11, FontStyle.Bold)
        Dim fontCell As New Font("Segoe UI", 10)
        Dim fontFooter As New Font("Segoe UI", 9, FontStyle.Italic)

        Dim margeGauche As Integer = 60
        Dim y As Integer = 60
        Dim largeurTable As Integer = 700
        Dim hauteurLigne As Integer = 30

        Dim bleuHeader As New SolidBrush(Color.FromArgb(0, 90, 170))
        Dim blanc As New SolidBrush(Color.White)
        Dim noir As New SolidBrush(Color.Black)
        Dim bleuLigne As New SolidBrush(Color.FromArgb(230, 240, 255))

        Dim titre As String = "GESPAIE - LISTE DES EMPLOYES"
        e.Graphics.DrawString(titre, fontTitre, noir, margeGauche + 200, y)
        y += 50

        ' Header
        e.Graphics.FillRectangle(bleuHeader, margeGauche, y, largeurTable, hauteurLigne)
        e.Graphics.DrawString("CODE", fontHeader, blanc, margeGauche + 10, y + 5)
        e.Graphics.DrawString("NOM", fontHeader, blanc, margeGauche + 60, y + 5)
        e.Graphics.DrawString("ADRESSE", fontHeader, blanc, margeGauche + 220, y + 5)
        e.Graphics.DrawString("TEL", fontHeader, blanc, margeGauche + 430, y + 5)
        e.Graphics.DrawString("RESPONSABLE", fontHeader, blanc, margeGauche + 540, y + 5)
        y += hauteurLigne

        For i = 0 To DataGridView1.Rows.Count - 1

            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(bleuLigne, margeGauche, y, largeurTable, hauteurLigne)
            End If

            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(0).Value.ToString(), fontCell, noir, margeGauche + 10, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(1).Value.ToString(), fontCell, noir, margeGauche + 60, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(2).Value.ToString(), fontCell, noir, margeGauche + 220, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(3).Value.ToString(), fontCell, noir, margeGauche + 430, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(4).Value.ToString(), fontCell, noir, margeGauche + 540, y + 5)

            y += hauteurLigne
        Next

        e.Graphics.DrawString("Imprimé le : " & Date.Now.ToString("dd/MM/yyyy HH:mm"),
                              fontFooter, noir, margeGauche, 1050)

    End Sub

    Private Sub ToolStripButton6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton6.Click
        Me.Close()

    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer
        i = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("veuillez sélectionner une employe", vbInformation, "Message")
        Else
            Dim idemployeselected As String
            idemployeselected = DataGridView1.Rows(i).Cells(0).Value
            requete = "delete from employe where idemploye =" + idemployeselected
            Dim rep As MsgBoxResult
            rep = MsgBox("ETES VOUS SUR?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Message de confirmation")
            If rep = vbYes Then
                connction()
                cmdsql()
                cmd.ExecuteNonQuery()
                con.Close()
                afficher()
            End If


        End If
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        Form6.ShowDialog()
    End Sub

    Private Sub ToolStripButton4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton4.Click
        Dim sac As String
        sac = InputBox("Entrez le employe à chercher", "Recherche", "info")
        connction()
        requete = "select * from employe where nomemploye like '%" + sac + "%'"
        Dim da As New OleDbDataAdapter
        da = New OleDbDataAdapter(requete, con)

        Dim dt As New DataTable
        Dim ds As New DataSet

        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        Dim cpt As Integer
        cpt = DataGridView1.Rows.Count
        nombre.Text = "Nombre de employe : " + cpt.ToString

    End Sub

    Private Sub ToolStripButton5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton5.Click
        afficher()
    End Sub

    Private Sub ToolStripButton3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton3.Click
        DirectCast(PrintPreviewDialog2, Form).WindowState = FormWindowState.Maximized
        PrintDocument2.DefaultPageSettings.Landscape = False
        PrintPreviewDialog2.ShowDialog()
    End Sub

    Private Sub DataGridView1_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub ToolStrip2_ItemClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles ToolStrip2.ItemClicked

    End Sub
End Class


' ==============================
' RENDERER BLEU
' ==============================
Public Class BlueToolStripRenderer2
    Inherits ToolStripProfessionalRenderer

    Public Sub New()
        MyBase.New(New BlueColorTable())
    End Sub

    Protected Overrides Sub OnRenderButtonBackground(ByVal e As ToolStripItemRenderEventArgs)
        If e.Item.Selected OrElse e.Item.Pressed Then
            Dim rect As New Rectangle(0, 0, e.Item.Width, e.Item.Height)
            e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(0, 120, 215)), rect)
        Else
            MyBase.OnRenderButtonBackground(e)
        End If
    End Sub
End Class


Public Class BlueColorTable2
    Inherits ProfessionalColorTable

    Public Overrides ReadOnly Property ToolStripGradientBegin As Color
        Get
            Return Color.FromArgb(0, 90, 170)
        End Get
    End Property

    Public Overrides ReadOnly Property ToolStripGradientMiddle As Color
        Get
            Return Color.FromArgb(0, 100, 190)
        End Get
    End Property

    Public Overrides ReadOnly Property ToolStripGradientEnd As Color
        Get
            Return Color.FromArgb(0, 90, 170)
        End Get
    End Property
End Class