Imports Microsoft.Data.SqlClient

Module modulkoneksi
    Public Function GetConnection() As SqlConnection
        Return New SqlConnection("Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\USERS\DAFFA SYARIF\SOURCE\REPOS\PROJECTUAS\PROJECTUAS\DATABASE1.MDF")
    End Function
End Module
