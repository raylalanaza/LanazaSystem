Imports MySql.Data.MySqlClient
Imports System.Configuration

Partial Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString

        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "SELECT COUNT(*) FROM users WHERE Username=@username AND Password=@password"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())

                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then
                        lblMessage.ForeColor = Drawing.Color.Green
                        lblMessage.Text = "✅ Login successfully!"
                        Response.Redirect("Welcome.aspx")
                    Else
                        lblMessage.ForeColor = Drawing.Color.Red
                        lblMessage.Text = "❌ Invalid username or password."
                    End If
                End Using

            Catch ex As Exception
                lblMessage.ForeColor = Drawing.Color.Red
                lblMessage.Text = "⚠️ Error: " & ex.Message
            End Try
        End Using
    End Sub
End Class
