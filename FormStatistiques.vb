Imports System.Data.OleDb
Imports System.Windows.Forms.DataVisualization.Charting

Public Class FormStatistiques
    Private Sub FormStatistiques_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR 1.0 - STATISTIQUES"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 1200
        Me.Height = 650
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()

        Dim chartWidth As Integer = (Me.Width - 60) / 2
        Dim chartHeight As Integer = (Me.Height - 120) / 2

        Chart1.Left = 20
        Chart1.Top = 60
        Chart1.Width = chartWidth
        Chart1.Height = chartHeight

        Chart2.Left = chartWidth + 40
        Chart2.Top = 60
        Chart2.Width = chartWidth
        Chart2.Height = chartHeight

        Chart3.Left = 20
        Chart3.Top = chartHeight + 80
        Chart3.Width = chartWidth
        Chart3.Height = chartHeight

        Chart4.Left = chartWidth + 40
        Chart4.Top = chartHeight + 80
        Chart4.Width = chartWidth
        Chart4.Height = chartHeight

        Dim charts() As Chart = {Chart1, Chart2, Chart3, Chart4}
        For Each chart As Chart In charts
            chart.BackColor = Color.FromArgb(20, 25, 50)
            chart.BorderlineColor = Color.FromArgb(40, 50, 90)
            chart.BorderlineDashStyle = ChartDashStyle.Solid
            chart.BorderlineWidth = 1
            chart.ChartAreas(0).BackColor = Color.FromArgb(20, 25, 50)
            chart.ChartAreas(0).AxisX.LabelStyle.ForeColor = Color.FromArgb(180, 180, 200)
            chart.ChartAreas(0).AxisY.LabelStyle.ForeColor = Color.FromArgb(180, 180, 200)
            chart.ChartAreas(0).AxisX.LineColor = Color.FromArgb(40, 50, 90)
            chart.ChartAreas(0).AxisY.LineColor = Color.FromArgb(40, 50, 90)
            chart.ChartAreas(0).AxisX.MajorGrid.LineColor = Color.FromArgb(40, 50, 90)
            chart.ChartAreas(0).AxisY.MajorGrid.LineColor = Color.FromArgb(40, 50, 90)
            chart.ChartAreas(0).AxisY.Interval = 1
            chart.Legends(0).BackColor = Color.FromArgb(20, 25, 50)
            chart.Legends(0).ForeColor = Color.FromArgb(180, 180, 200)
        Next

        loadVentesParMois()
        loadServicesParVentes()
        loadTopClients()
        loadStockProduits()
    End Sub

    Private Sub loadVentesParMois()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select month(datevente) as mois, count(*) as nbventes from vente group by month(datevente) order by month(datevente)", con)
            Dim dt As New DataTable
            da.Fill(dt)
            con.Close()

            Chart1.Series.Clear()
            Chart1.Titles.Clear()
            Chart1.Titles.Add("Ventes par Mois")
            Chart1.Titles(0).ForeColor = Color.FromArgb(255, 140, 0)
            Chart1.Titles(0).Font = New Font("Segoe UI", 10, FontStyle.Bold)

            Dim series As New Series("Ventes")
            series.ChartType = SeriesChartType.Column
            series.Color = Color.FromArgb(255, 140, 0)
            series.IsValueShownAsLabel = True
            series.LabelForeColor = Color.White

            For Each row As DataRow In dt.Rows
                Dim moisNom As String = ""
                Select Case CInt(row("mois"))
                    Case 1 : moisNom = "Jan"
                    Case 2 : moisNom = "Fév"
                    Case 3 : moisNom = "Mar"
                    Case 4 : moisNom = "Avr"
                    Case 5 : moisNom = "Mai"
                    Case 6 : moisNom = "Jun"
                    Case 7 : moisNom = "Jul"
                    Case 8 : moisNom = "Aoû"
                    Case 9 : moisNom = "Sep"
                    Case 10 : moisNom = "Oct"
                    Case 11 : moisNom = "Nov"
                    Case 12 : moisNom = "Déc"
                End Select
                series.Points.AddXY(moisNom, CInt(row("nbventes")))
            Next

            Chart1.Series.Add(series)
            Chart1.ChartAreas(0).AxisX.Title = "Mois"
            Chart1.ChartAreas(0).AxisX.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart1.ChartAreas(0).AxisY.Title = "Nb Ventes"
            Chart1.ChartAreas(0).AxisY.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart1.ChartAreas(0).AxisY.Interval = 1
        Catch ex As Exception
            MsgBox("Chart1 Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadServicesParVentes()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select s.nomservice, count(v.idvente) as nbventes from vente v, service s where v.idservice = s.idservice group by s.nomservice", con)
            Dim dt As New DataTable
            da.Fill(dt)
            con.Close()

            Chart2.Series.Clear()
            Chart2.Titles.Clear()
            Chart2.Titles.Add("Services les + vendus")
            Chart2.Titles(0).ForeColor = Color.FromArgb(255, 140, 0)
            Chart2.Titles(0).Font = New Font("Segoe UI", 10, FontStyle.Bold)

            Dim series As New Series("Services")
            series.ChartType = SeriesChartType.Pie
            series.Label = "#VALX : #VALY (#PERCENT{P0})"
            series.LabelForeColor = Color.White

            Dim colors() As Color = {
                Color.FromArgb(255, 140, 0),
                Color.FromArgb(0, 150, 200),
                Color.FromArgb(100, 200, 100),
                Color.FromArgb(200, 100, 100),
                Color.FromArgb(150, 100, 200)
            }

            Dim i As Integer = 0
            For Each row As DataRow In dt.Rows
                Dim point As New DataPoint()
                point.SetValueXY(row("nomservice").ToString(), CInt(row("nbventes")))
                point.Color = colors(i Mod colors.Length)
                series.Points.Add(point)
                i += 1
            Next

            Chart2.Series.Add(series)
        Catch ex As Exception
            MsgBox("Chart2 Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadTopClients()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select top 5 c.nomclient, count(v.idvente) as nbventes from vente v, client c where v.idclient = c.idclient group by c.nomclient order by count(v.idvente) desc", con)
            Dim dt As New DataTable
            da.Fill(dt)
            con.Close()

            Chart3.Series.Clear()
            Chart3.Titles.Clear()
            Chart3.Titles.Add("Top 5 Clients")
            Chart3.Titles(0).ForeColor = Color.FromArgb(255, 140, 0)
            Chart3.Titles(0).Font = New Font("Segoe UI", 10, FontStyle.Bold)

            Dim series As New Series("Clients")
            series.ChartType = SeriesChartType.Bar
            series.Color = Color.FromArgb(0, 150, 200)
            series.IsValueShownAsLabel = True
            series.LabelForeColor = Color.White

            For Each row As DataRow In dt.Rows
                series.Points.AddXY(row("nomclient").ToString(), CInt(row("nbventes")))
            Next

            Chart3.Series.Add(series)
            Chart3.ChartAreas(0).AxisX.Title = "Clients"
            Chart3.ChartAreas(0).AxisX.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart3.ChartAreas(0).AxisY.Title = "Nb Ventes"
            Chart3.ChartAreas(0).AxisY.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart3.ChartAreas(0).AxisY.Interval = 1
        Catch ex As Exception
            MsgBox("Chart3 Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub loadStockProduits()
        Try
            connction()
            Dim da As New OleDbDataAdapter("select nomproduit, quantite, seuilalerte from produit order by quantite asc", con)
            Dim dt As New DataTable
            da.Fill(dt)
            con.Close()

            Chart4.Series.Clear()
            Chart4.Titles.Clear()
            Chart4.Titles.Add("Stock par Produit")
            Chart4.Titles(0).ForeColor = Color.FromArgb(255, 140, 0)
            Chart4.Titles(0).Font = New Font("Segoe UI", 10, FontStyle.Bold)

            Dim seriesStock As New Series("Stock")
            seriesStock.ChartType = SeriesChartType.Column
            seriesStock.IsValueShownAsLabel = True
            seriesStock.LabelForeColor = Color.White

            For Each row As DataRow In dt.Rows
                Dim quantite As Integer = CInt(row("quantite"))
                Dim seuil As Integer = CInt(row("seuilalerte"))
                Dim point As New DataPoint()
                point.SetValueXY(row("nomproduit").ToString(), quantite)
                If quantite <= seuil Then
                    point.Color = Color.FromArgb(255, 80, 80)
                Else
                    point.Color = Color.FromArgb(100, 200, 100)
                End If
                seriesStock.Points.Add(point)
            Next

            Chart4.Series.Add(seriesStock)
            Chart4.ChartAreas(0).AxisX.Title = "Produits"
            Chart4.ChartAreas(0).AxisX.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart4.ChartAreas(0).AxisY.Title = "Quantité"
            Chart4.ChartAreas(0).AxisY.TitleForeColor = Color.FromArgb(180, 180, 200)
            Chart4.ChartAreas(0).AxisY.Interval = 1
        Catch ex As Exception
            MsgBox("Chart4 Erreur : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub
End Class