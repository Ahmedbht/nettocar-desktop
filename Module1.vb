Imports System.Data.OleDb
Module Module1
    Public con As New OleDbConnection
    Public requete As String
    Public cmd As New OleDbCommand
    Public Sub connction()
        If con.State = ConnectionState.Open Then
            con.Close()
        End If
        con.ConnectionString = "Provider = Microsoft.ACE.OLEDB.12.0; Data Source = nettocar.mdb"
        con.Open()
    End Sub
    Public Sub cmdsql()
        cmd.Connection = con
        cmd.CommandText = requete
    End Sub
End Module