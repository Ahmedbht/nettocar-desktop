Imports System.Data.OleDb
Imports System.Drawing.Printing

Public Class Form15
    Private Sub Form15_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - GESTION DES INTERVENTIONS"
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
        requete = "select * from intervention"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()

        DataGridView1.Columns("photo").Visible = False
        If Not DataGridView1.Columns.Contains("photoImg") Then
            Dim imgCol As New DataGridViewImageColumn()
            imgCol.Name = "photoImg"
            imgCol.HeaderText = "Photo"
            imgCol.Width = 250
            imgCol.ImageLayout = DataGridViewImageCellLayout.Stretch
            DataGridView1.Columns.Add(imgCol)
        End If

        DataGridView1.RowTemplate.Height = 250

        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            Dim path As String = ""
            If DataGridView1.Rows(i).Cells("photo").Value IsNot Nothing Then
                path = DataGridView1.Rows(i).Cells("photo").Value.ToString()
            End If
            If path <> "" And System.IO.File.Exists(path) Then
                DataGridView1.Rows(i).Cells("photoImg").Value = Image.FromFile(path)
            End If
        Next

        nombre.Text = "Nombre d'interventions : " & DataGridView1.Rows.Count.ToString()
        nombre.ForeColor = Color.White
        nombre.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        nombre.Left = (Me.Width - nombre.Width) / 2
        nombre.Top = ToolStrip1.Height + Label1.Height + 10
    End Sub

    Private Sub DataGridView1_CellDoubleClick(ByVal sender As Object, ByVal e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex

        Dim f As New Form16
        f.isEditing = True

        f.idinterventionVal = DataGridView1.Rows(i).Cells("idintervention").Value.ToString()
        f.ancienIDVal = DataGridView1.Rows(i).Cells("idintervention").Value.ToString()

        Try
            f.idclientVal = CInt(DataGridView1.Rows(i).Cells("idclient").Value)
        Catch
            f.idclientVal = 1
        End Try

        Try
            f.idagenceVal = CInt(DataGridView1.Rows(i).Cells("idagence").Value)
        Catch
            f.idagenceVal = 1
        End Try

        f.idserviceVal = DataGridView1.Rows(i).Cells("idservice").Value.ToString()

        Try
            f.idemployeVal = CInt(DataGridView1.Rows(i).Cells("idemploye").Value)
        Catch
            f.idemployeVal = 1
        End Try

        Try
            f.dateVal = CDate(DataGridView1.Rows(i).Cells("dateintervention").Value).ToString("dd/MM/yyyy")
        Catch
            f.dateVal = ""
        End Try

        f.statutVal = DataGridView1.Rows(i).Cells("statut").Value.ToString()
        f.obsVal = DataGridView1.Rows(i).Cells("observations").Value.ToString()

        If DataGridView1.Rows(i).Cells("photo").Value IsNot Nothing Then
            f.photoVal = DataGridView1.Rows(i).Cells("photo").Value.ToString()
        End If

        f.Button1.Text = "Enregistrer"
        f.ShowDialog()
        afficher()
    End Sub

    Private Sub ToolStripButton1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton1.Click
        connction()
        Dim da As New OleDbDataAdapter("select max(idintervention) from intervention", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        Dim maxID As Integer = 0
        If Not IsDBNull(dt.Rows(0)(0)) Then maxID = CInt(dt.Rows(0)(0))
        Form16.idintervention.Text = (maxID + 1).ToString()
        Form16.Button1.Text = "Ajouter"
        Form16.ShowDialog()
        afficher()
    End Sub

    Private Sub ToolStripButton2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripButton2.Click
        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner une intervention", vbInformation, "Message")
        Else
            Dim idSelected As String = DataGridView1.Rows(i).Cells(0).Value.ToString()
            Dim rep As MsgBoxResult = MsgBox("ETES VOUS SUR?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
            If rep = vbYes Then
                requete = "delete from intervention where idintervention = " & idSelected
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
        requete = "select * from intervention where idclient like '%" & sac & "%'"
        Dim da As New OleDbDataAdapter(requete, con)
        Dim dt As New DataTable
        da.Fill(dt)
        DataGridView1.DataSource = dt.DefaultView
        con.Close()
        nombre.Text = "Nombre d'interventions : " & DataGridView1.Rows.Count.ToString()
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
        e.Graphics.DrawString("NETTOCAR - LISTE DES INTERVENTIONS", fontTitre, noir, margeGauche + 150, y)
        y += 50
        e.Graphics.FillRectangle(header, margeGauche, y, largeurTable, hauteurLigne)
        e.Graphics.DrawString("ID", fontHeader, blanc, margeGauche + 10, y + 5)
        e.Graphics.DrawString("CLIENT", fontHeader, blanc, margeGauche + 50, y + 5)
        e.Graphics.DrawString("AGENCE", fontHeader, blanc, margeGauche + 180, y + 5)
        e.Graphics.DrawString("SERVICE", fontHeader, blanc, margeGauche + 310, y + 5)
        e.Graphics.DrawString("DATE", fontHeader, blanc, margeGauche + 430, y + 5)
        e.Graphics.DrawString("STATUT", fontHeader, blanc, margeGauche + 540, y + 5)
        y += hauteurLigne
        For i = 0 To DataGridView1.Rows.Count - 1
            If i Mod 2 = 0 Then
                e.Graphics.FillRectangle(ligneAlt, margeGauche, y, largeurTable, hauteurLigne)
            End If
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(0).Value.ToString(), fontCell, noir, margeGauche + 10, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(1).Value.ToString(), fontCell, noir, margeGauche + 50, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(2).Value.ToString(), fontCell, noir, margeGauche + 180, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(3).Value.ToString(), fontCell, noir, margeGauche + 310, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(5).Value.ToString(), fontCell, noir, margeGauche + 430, y + 5)
            e.Graphics.DrawString(DataGridView1.Rows(i).Cells(6).Value.ToString(), fontCell, noir, margeGauche + 540, y + 5)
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
        If DataGridView1.CurrentCell Is Nothing Then
            MsgBox("Veuillez sélectionner une intervention!", vbInformation, "Message")
            Exit Sub
        End If

        Dim i As Integer = DataGridView1.CurrentCell.RowIndex
        If i = -1 Then
            MsgBox("Veuillez sélectionner une intervention!", vbInformation, "Message")
            Exit Sub
        End If

        ' Get intervention data using column names
        Dim idintervention As String = DataGridView1.Rows(i).Cells("idintervention").Value.ToString()
        Dim idclient As Integer = CInt(DataGridView1.Rows(i).Cells("idclient").Value)
        Dim idvoiture As Integer = 0
        Dim idservice As String = DataGridView1.Rows(i).Cells("idservice").Value.ToString()
        Dim idemploye As Integer = CInt(DataGridView1.Rows(i).Cells("idemploye").Value)
        Dim idagence As Integer = CInt(DataGridView1.Rows(i).Cells("idagence").Value)
        Dim statut As String = DataGridView1.Rows(i).Cells("statut").Value.ToString()

        ' Check if already terminated
        If statut = "Terminé" Then
            MsgBox("Cette intervention est déjà terminée!", vbInformation, "Message")
            Exit Sub
        End If

        ' Get voiture for this client
        connction()
        Dim daVoiture As New OleDbDataAdapter("select top 1 idvoiture from voiture where idclient = " & idclient, con)
        Dim dtVoiture As New DataTable
        daVoiture.Fill(dtVoiture)
        con.Close()
        If dtVoiture.Rows.Count > 0 Then
            idvoiture = CInt(dtVoiture.Rows(0)(0))
        End If

        ' Get service price
        connction()
        Dim daService As New OleDbDataAdapter("select prix from service where idservice = '" & idservice & "'", con)
        Dim dtService As New DataTable
        daService.Fill(dtService)
        con.Close()
        Dim montant As Double = 0
        If dtService.Rows.Count > 0 Then
            montant = CDbl(dtService.Rows(0)(0))
        End If

        ' Check promotion
        connction()
        Dim daCount As New OleDbDataAdapter("select count(*) from vente where idclient = " & idclient & " and month(datevente) = month(date()) and year(datevente) = year(date())", con)
        Dim dtCount As New DataTable
        daCount.Fill(dtCount)
        con.Close()
        Dim nbVisites As Integer = CInt(dtCount.Rows(0)(0))
        Dim remise As Double = 0

        connction()
        Dim daPromo As New OleDbDataAdapter("select * from promotion where nbvisites = " & (nbVisites + 1), con)
        Dim dtPromo As New DataTable
        daPromo.Fill(dtPromo)
        con.Close()
        If dtPromo.Rows.Count > 0 Then
            remise = CDbl(dtPromo.Rows(0)("remise"))
            MsgBox("🎉 Promotion appliquée! Remise: " & remise & "%", vbInformation, "Promotion")
        End If

        ' Check abonnement
        connction()
        Dim daAbo As New OleDbDataAdapter("select * from abonnement where idclient = " & idclient & " and statut = 'Actif' and datefin >= date()", con)
        Dim dtAbo As New DataTable
        daAbo.Fill(dtAbo)
        con.Close()
        If dtAbo.Rows.Count > 0 Then
            Dim nblavages As Integer = CInt(dtAbo.Rows(0)("nblavages"))
            If nblavages = -1 Or nblavages > 0 Then
                montant = 0
                remise = 100
                MsgBox("✅ Abonnement actif — Montant = 0 DH!", vbInformation, "Abonnement")
                ' Reduce lavages
                If nblavages > 0 Then
                    Dim idabo As Integer = CInt(dtAbo.Rows(0)("idabonnement"))
                    connction()
                    Dim cmdAbo As New OleDbCommand("update abonnement set nblavages = nblavages - 1 where idabonnement = " & idabo, con)
                    cmdAbo.ExecuteNonQuery()
                    con.Close()
                End If
            End If
        End If

        ' Calculate final montant
        Dim montantFinal As Double = montant - (montant * remise / 100)

        ' Get max vente id
        connction()
        Dim daMax As New OleDbDataAdapter("select max(idvente) from vente", con)
        Dim dtMax As New DataTable
        daMax.Fill(dtMax)
        con.Close()
        Dim maxID As Integer = 0
        If Not IsDBNull(dtMax.Rows(0)(0)) Then maxID = CInt(dtMax.Rows(0)(0))
        Dim newID As Integer = maxID + 1

        ' Insert vente
        connction()
        Dim dateFormat As String = Format(Now, "MM/dd/yyyy")
        Dim cmdVente As New OleDbCommand("insert into vente values(" & newID & "," & idclient & "," & idvoiture & ",'" & idservice & "'," & idemploye & "," & idagence & ",#" & dateFormat & "#," & montantFinal & "," & remise & ")", con)
        cmdVente.ExecuteNonQuery()
        con.Close()

        ' Update intervention statut to Terminé
        connction()
        Dim cmdInt As New OleDbCommand("update intervention set statut = 'Terminé' where idintervention = " & idintervention, con)
        cmdInt.ExecuteNonQuery()
        con.Close()

        ' Open facture
        ' Show facture message and open print
        ' Open facture
        Dim rep As MsgBoxResult = MsgBox("Intervention terminée! Vente créée avec succès." & vbNewLine & "Voulez-vous imprimer la facture?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
        If rep = vbYes Then
            Form19.afficher()
            ' Select the new vente row
            For Each row As DataGridViewRow In Form19.DataGridView1.Rows
                If row.Cells(0).Value.ToString() = newID.ToString() Then
                    Form19.DataGridView1.CurrentCell = row.Cells(0)
                    Exit For
                End If
            Next
            ' Print facture
            Form19.ToolStripButton7.PerformClick()
        End If

        afficher()
    End Sub
End Class