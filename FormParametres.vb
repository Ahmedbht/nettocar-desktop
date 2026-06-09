Imports System.Data.OleDb

Public Class FormParametres
    Private Sub FormParametres_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim icone As New Icon("logonettocar.ico")
        Me.Icon = icone
        Me.Text = "NETTOCAR - PARAMETRES"
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.Width = 500
        Me.Height = 450
        Me.BackColor = Color.FromArgb(13, 17, 35)
        Me.CenterToScreen()

        Label1.ForeColor = Color.White
        Label2.ForeColor = Color.White
        Label3.ForeColor = Color.White
        Label4.ForeColor = Color.White
        Label5.ForeColor = Color.White

        btnSave.BackColor = Color.FromArgb(255, 140, 0)
        btnSave.ForeColor = Color.White
        btnSave.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.FlatAppearance.BorderSize = 0

        Button1.BackColor = Color.FromArgb(40, 50, 90)
        Button1.ForeColor = Color.White
        Button1.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button1.FlatStyle = FlatStyle.Flat
        Button1.FlatAppearance.BorderSize = 0
        Button1.Text = "💾 Sauvegarder DB"

        Button2.BackColor = Color.FromArgb(180, 30, 30)
        Button2.ForeColor = Color.White
        Button2.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Button2.FlatStyle = FlatStyle.Flat
        Button2.FlatAppearance.BorderSize = 0
        Button2.Text = "🔄 Restaurer DB"

        connction()
        Dim da As New OleDbDataAdapter("select * from parametres", con)
        Dim dt As New DataTable
        da.Fill(dt)
        con.Close()
        If dt.Rows.Count > 0 Then
            txtNom.Text = dt.Rows(0)("nomSociete").ToString()
            txtAdresse.Text = dt.Rows(0)("adresse").ToString()
            txtTel.Text = dt.Rows(0)("telephone").ToString()
            txtEmail.Text = dt.Rows(0)("email").ToString()
            txtVille.Text = dt.Rows(0)("ville").ToString()
        End If
    End Sub

    Private Sub TextBox_GotFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles txtNom.GotFocus, txtAdresse.GotFocus, txtTel.GotFocus, txtEmail.GotFocus, txtVille.GotFocus
        sender.BackColor = Color.FromArgb(40, 50, 90)
        sender.ForeColor = Color.FromArgb(255, 140, 0)
    End Sub

    Private Sub TextBox_LostFocus(ByVal sender As Object, ByVal e As EventArgs) _
        Handles txtNom.LostFocus, txtAdresse.LostFocus, txtTel.LostFocus, txtEmail.LostFocus, txtVille.LostFocus
        sender.BackColor = Color.FromArgb(18, 23, 45)
        sender.ForeColor = Color.FromArgb(210, 215, 235)
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        If txtNom.Text = "" Then
            MsgBox("Veuillez entrer le nom de la société !", vbExclamation, "Message")
            Exit Sub
        End If
        connction()
        Try
            Dim da As New OleDbDataAdapter("select * from parametres", con)
            Dim dt As New DataTable
            da.Fill(dt)
            If dt.Rows.Count > 0 Then
                requete = "update parametres set nomSociete='" & txtNom.Text & "'" &
                          ", adresse='" & txtAdresse.Text & "'" &
                          ", telephone='" & txtTel.Text & "'" &
                          ", email='" & txtEmail.Text & "'" &
                          ", ville='" & txtVille.Text & "'"
            Else
                requete = "insert into parametres values('" & txtNom.Text & "','" & txtAdresse.Text & "','" & txtTel.Text & "','" & txtEmail.Text & "','" & txtVille.Text & "')"
            End If
            cmdsql()
            cmd.ExecuteNonQuery()
            con.Close()
            MsgBox("Paramètres enregistrés avec succès !", vbInformation, "Message")
        Catch ex As Exception
            MsgBox("Erreur : " & ex.Message, vbExclamation, "Message")
            con.Close()
        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Try
            Dim source As String = Application.StartupPath & "\nettocar.mdb"
            Dim backupFolder As String = Application.StartupPath & "\backup\"

            If Not System.IO.Directory.Exists(backupFolder) Then
                System.IO.Directory.CreateDirectory(backupFolder)
            End If

            Dim destination As String = backupFolder & "nettocar_backup_" & Format(Now, "dd-MM-yyyy_HH-mm") & ".mdb"
            System.IO.File.Copy(source, destination, True)

            MsgBox("✅ Sauvegarde effectuée avec succès !" & vbNewLine & "Fichier : " & destination, vbInformation, "Backup")
        Catch ex As Exception
            MsgBox("Erreur backup : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Try
            Dim openDialog As New OpenFileDialog()
            openDialog.Filter = "Access Database|*.mdb"
            openDialog.Title = "Choisir le fichier de sauvegarde"
            openDialog.InitialDirectory = Application.StartupPath & "\backup\"

            If openDialog.ShowDialog() = DialogResult.OK Then
                Dim rep As MsgBoxResult = MsgBox("ETES VOUS SUR de restaurer cette sauvegarde ? Les données actuelles seront remplacées!", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Confirmation")
                If rep = vbYes Then
                    Try
                        con.Close()
                    Catch
                    End Try

                    Dim destination As String = Application.StartupPath & "\nettocar.mdb"
                    System.IO.File.Copy(openDialog.FileName, destination, True)

                    MsgBox("✅ Base de données restaurée avec succès ! L'application va redémarrer.", vbInformation, "Restauration")
                    Application.Restart()
                End If
            End If
        Catch ex As Exception
            MsgBox("Erreur restauration : " & ex.Message, vbExclamation, "Erreur")
        End Try
    End Sub
End Class