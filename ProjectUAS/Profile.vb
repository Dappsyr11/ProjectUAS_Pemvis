Public Class Profile
    Public Sub SetProfile(username As String, nim As String)
        Label1.Text = username
        Label2.Text = nim
    End Sub

    Private Sub Profile_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class