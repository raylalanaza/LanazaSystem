Imports MySql.Data.MySqlClient
Imports System.Configuration

Partial Class Register
    Inherits System.Web.UI.Page

    Protected Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString

        Using conn As New MySqlConnection(connStr)
            Try
                conn.Open()
                Dim query As String = "INSERT INTO users (Username, Password) VALUES (@username, @password)"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim())
                    cmd.ExecuteNonQuery()

                    lblMessage.ForeColor = Drawing.Color.Green
                    lblMessage.Text = "✅ Registration successful! <a href='Login.aspx'>Login here</a>"
                    txtUsername.Text = ""
                    txtPassword.Text = ""
                End Using
            Catch ex As MySqlException
                lblMessage.ForeColor = Drawing.Color.Red
                lblMessage.Text = "Error: " & ex.Message
            End Try
        End Using
    End Sub
End Class
