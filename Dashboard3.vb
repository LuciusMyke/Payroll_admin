<<<<<<< HEAD
﻿Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing

Public Class Dashboard3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dashboard2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Dashboard3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserNames()
    End Sub

    Private Sub LoadUserNames()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT DISTINCT email FROM attendance"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                Try
                    connection.Open()
                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    If reader.HasRows Then
                        While reader.Read()
                            ComboBox1.Items.Add(reader("email").ToString())
                        End While
                    End If
                    reader.Close()
                Catch ex As Exception
                    MessageBox.Show("Error loading user names: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT `email`,DATE_FORMAT(`Date`, '%M %e %Y') AS Date,DATE_FORMAT(`TimeIn`, '%h:%i %p') AS TimeIn, DATE_FORMAT(`TimeOut`, '%h:%i %p') AS TimeOut, CONCAT(FLOOR(`Duration` / 60), 'h ', `Duration` % 60, 'm') AS Duration FROM attendance WHERE email = @UserName"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@UserName", selectedUserName)
                Dim adapter As New MySqlDataAdapter(command)
                Dim table As New DataTable()

                Try
                    connection.Open()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table

                    DataGridView1.Columns("email").Visible = False
                    DataGridView1.Columns("Date").HeaderText = "Date"
                    DataGridView1.Columns("TimeIn").HeaderText = "Time In"
                    DataGridView1.Columns("TimeOut").HeaderText = "Time Out"
                    DataGridView1.Columns("Duration").HeaderText = "Duration"

                    DataGridView1.AutoResizeColumns()
                Catch ex As Exception
                    MessageBox.Show("Error loading user records: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub DataGridView1_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub



    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
  
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = OpenFileDialog1.FileName
            InsertImage(filePath)
            MessageBox.Show("Schedule successfully uploaded!")
        End If
    End Sub


    Private Sub InsertImage(filePath As String)
        Dim imageData As Byte()
        Using fs As FileStream = New FileStream(filePath, FileMode.Open, FileAccess.Read)
            Using br As New BinaryReader(fs)
                imageData = br.ReadBytes(CInt(fs.Length))
            End Using
        End Using

        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Using cmd As New MySqlCommand("UPDATE userr SET schedule = @ImageData WHERE email = @Email", conn)
                cmd.Parameters.Add("@ImageData", MySqlDbType.LongBlob).Value = imageData
                cmd.Parameters.AddWithValue("@Email", selectedUserName)
                Try
                    cmd.ExecuteNonQuery()

                Catch ex As Exception
                    MessageBox.Show("Error: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub


    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
            Dim selectedEmail As String = selectedRow.Cells("email").Value.ToString()

            Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
            Dim query As String = "DELETE FROM attendance WHERE email = @Email"

            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@Email", selectedEmail)

                    Try
                        connection.Open()
                        command.ExecuteNonQuery()
                        DataGridView1.Rows.Remove(selectedRow)
                        MessageBox.Show("Record deleted successfully.")
                    Catch ex As Exception
                        MessageBox.Show("Error: " & ex.Message)
                    End Try
                End Using
            End Using
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub
End Class
=======
﻿Imports MySql.Data.MySqlClient
Imports System.IO
Imports System.Drawing

Public Class Dashboard3
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dashboard2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs)

    End Sub

    Private Sub Dashboard3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUserNames()
    End Sub

    Private Sub LoadUserNames()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT DISTINCT email FROM attendance"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                Try
                    connection.Open()
                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    If reader.HasRows Then
                        While reader.Read()
                            ComboBox1.Items.Add(reader("email").ToString())
                        End While
                    End If
                    reader.Close()
                Catch ex As Exception
                    MessageBox.Show("Error loading user names: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT `email`,DATE_FORMAT(`Date`, '%M %e %Y') AS Date,DATE_FORMAT(`TimeIn`, '%h:%i %p') AS TimeIn, DATE_FORMAT(`TimeOut`, '%h:%i %p') AS TimeOut, CONCAT(FLOOR(`Duration` / 60), 'h ', `Duration` % 60, 'm') AS Duration FROM attendance WHERE email = @UserName"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@UserName", selectedUserName)
                Dim adapter As New MySqlDataAdapter(command)
                Dim table As New DataTable()

                Try
                    connection.Open()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table

                    DataGridView1.Columns("email").Visible = False
                    DataGridView1.Columns("Date").HeaderText = "Date"
                    DataGridView1.Columns("TimeIn").HeaderText = "Time In"
                    DataGridView1.Columns("TimeOut").HeaderText = "Time Out"
                    DataGridView1.Columns("Duration").HeaderText = "Duration"

                    DataGridView1.AutoResizeColumns()
                Catch ex As Exception
                    MessageBox.Show("Error loading user records: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub DataGridView1_CellContentClick_1(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePicker1.ValueChanged

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub



    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
  
        If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = OpenFileDialog1.FileName
            InsertImage(filePath)
            MessageBox.Show("Schedule successfully uploaded!")
        End If
    End Sub


    Private Sub InsertImage(filePath As String)
        Dim imageData As Byte()
        Using fs As FileStream = New FileStream(filePath, FileMode.Open, FileAccess.Read)
            Using br As New BinaryReader(fs)
                imageData = br.ReadBytes(CInt(fs.Length))
            End Using
        End Using

        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Using conn As New MySqlConnection(connectionString)
            conn.Open()
            Using cmd As New MySqlCommand("UPDATE userr SET schedule = @ImageData WHERE email = @Email", conn)
                cmd.Parameters.Add("@ImageData", MySqlDbType.LongBlob).Value = imageData
                cmd.Parameters.AddWithValue("@Email", selectedUserName)
                Try
                    cmd.ExecuteNonQuery()

                Catch ex As Exception
                    MessageBox.Show("Error: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub


    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
            Dim selectedEmail As String = selectedRow.Cells("email").Value.ToString()

            Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
            Dim query As String = "DELETE FROM attendance WHERE email = @Email"

            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@Email", selectedEmail)

                    Try
                        connection.Open()
                        command.ExecuteNonQuery()
                        DataGridView1.Rows.Remove(selectedRow)
                        MessageBox.Show("Record deleted successfully.")
                    Catch ex As Exception
                        MessageBox.Show("Error: " & ex.Message)
                    End Try
                End Using
            End Using
        Else
            MessageBox.Show("Please select a row to delete.")
        End If
    End Sub
End Class
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
