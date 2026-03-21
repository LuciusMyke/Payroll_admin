<<<<<<< HEAD
﻿Imports MySql.Data.MySqlClient
Imports BCrypt.Net

Public Class Login

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim email As String = TextBox1.Text
        Dim password As String = TextBox2.Text

        If AuthenticateUser(email, password) Then
            loginOTP.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Function AuthenticateUser(email As String, password As String) As Boolean
        Dim connStr As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim conn As New MySqlConnection(connStr)
        Try
            conn.Open()

            Dim query As String = "SELECT * FROM admin WHERE email = @Email"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Email", email)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim storedHash As String = reader("password").ToString()
                If BCrypt.Net.BCrypt.Verify(password, storedHash) Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            Return False
        Finally
            conn.Close()
        End Try
    End Function

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
=======
﻿Imports MySql.Data.MySqlClient
Imports BCrypt.Net

Public Class Login

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim email As String = TextBox1.Text
        Dim password As String = TextBox2.Text

        If AuthenticateUser(email, password) Then
            loginOTP.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Function AuthenticateUser(email As String, password As String) As Boolean
        Dim connStr As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim conn As New MySqlConnection(connStr)
        Try
            conn.Open()

            Dim query As String = "SELECT * FROM admin WHERE email = @Email"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@Email", email)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                Dim storedHash As String = reader("password").ToString()
                If BCrypt.Net.BCrypt.Verify(password, storedHash) Then
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            Return False
        Finally
            conn.Close()
        End Try
    End Function

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
End Class