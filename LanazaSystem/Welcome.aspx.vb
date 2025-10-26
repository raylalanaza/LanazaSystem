Public Class Welcome
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        ' Optional: You can add session checks here
    End Sub

    Protected Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ' Clear session and redirect to login
        Session.Clear()
        Response.Redirect("Login.aspx")
    End Sub
End Class
