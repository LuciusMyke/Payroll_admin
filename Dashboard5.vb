<<<<<<< HEAD
﻿Imports MySql.Data.MySqlClient

Public Class Dashboard5
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dashboard2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dashboard3.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserNames()
    End Sub

    Private Sub LoadUserNames()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT email, fb FROM admin WHERE fb IS NOT NULL AND fb <> '' AND email IS NOT NULL AND email <> ''"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                Dim adapter As New MySqlDataAdapter(command)
                Dim table As New DataTable()
                Try
                    connection.Open()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table
                    DataGridView1.Columns("email").HeaderText = "Name"
                    DataGridView1.Columns("email").DataPropertyName = "email"
                    DataGridView1.Columns("fb").HeaderText = "Feedback"
                    DataGridView1.Columns("fb").DataPropertyName = "fb"
                    DataGridView1.AutoResizeColumns()
                Catch ex As Exception
                    MessageBox.Show("Error loading user records: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
=======
﻿Imports MySql.Data.MySqlClient

Public Class Dashboard5
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dashboard2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dashboard3.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserNames()
    End Sub

    Private Sub LoadUserNames()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT email, fb FROM admin WHERE fb IS NOT NULL AND fb <> '' AND email IS NOT NULL AND email <> ''"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                Dim adapter As New MySqlDataAdapter(command)
                Dim table As New DataTable()
                Try
                    connection.Open()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table
                    DataGridView1.Columns("email").HeaderText = "Name"
                    DataGridView1.Columns("email").DataPropertyName = "email"
                    DataGridView1.Columns("fb").HeaderText = "Feedback"
                    DataGridView1.Columns("fb").DataPropertyName = "fb"
                    DataGridView1.AutoResizeColumns()
                Catch ex As Exception
                    MessageBox.Show("Error loading user records: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
