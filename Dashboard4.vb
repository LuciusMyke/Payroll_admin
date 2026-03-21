<<<<<<< HEAD
﻿Imports MySql.Data.MySqlClient

Public Class Dashboard4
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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub LoadComboBox2Options(email As String, month As Integer)
        ComboBox2.Items.Clear()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT COUNT(*) FROM attendance WHERE email = @Email AND MONTH(Date) = @Month"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Email", email)
                command.Parameters.AddWithValue("@Month", month)

                Try
                    connection.Open()
                    Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())

                    If count >= 15 Then
                        ComboBox2.Items.Add("15 rows")
                    End If
                    If count >= 30 Then
                        ComboBox2.Items.Add("30 rows")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error loading ComboBox2 options: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub LoadComboBox3Options(email As String)
        ComboBox3.Items.Clear()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT DISTINCT MONTH(Date) AS Month FROM attendance WHERE email = @Email ORDER BY Month"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Email", email)

                Try
                    connection.Open()
                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    If reader.HasRows Then
                        While reader.Read()
                            Dim monthNumber As Integer = reader.GetInt32("Month")
                            If monthNumber >= 1 AndAlso monthNumber <= 12 Then
                                Dim monthName As String = New DateTime(1, monthNumber, 1).ToString("MMMM")
                                ComboBox3.Items.Add(monthName)
                            End If
                        End While
                    End If
                    reader.Close()
                Catch ex As Exception
                    MessageBox.Show("Error loading ComboBox3 options: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex <> -1 Then
            Dim selectedEmail As String = ComboBox1.SelectedItem.ToString()
            LoadComboBox3Options(selectedEmail)
            ComboBox2.Items.Clear()
            TextBox2.Clear()
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        LoadUserData()
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.SelectedIndex <> -1 AndAlso ComboBox1.SelectedIndex <> -1 Then
            Dim selectedEmail As String = ComboBox1.SelectedItem.ToString()
            Dim selectedMonthName As String = ComboBox3.SelectedItem.ToString()
            Dim monthNumber As Integer
            Try
                monthNumber = DateTime.ParseExact(selectedMonthName, "MMMM", Globalization.CultureInfo.InvariantCulture).Month
                LoadComboBox2Options(selectedEmail, monthNumber)
                TextBox2.Clear()
            Catch ex As Exception
                MessageBox.Show("Error parsing month: " & ex.Message)
            End Try
        End If
    End Sub

    Private totalUnitHours As Integer = 0
    Private unitHour As Integer = 0

    Private Sub LoadUserData()
        If ComboBox1.SelectedIndex = -1 Or ComboBox2.SelectedIndex = -1 Or ComboBox3.SelectedIndex = -1 Then
            Return
        End If

        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim selectionCriteria As String = ComboBox2.SelectedItem.ToString()
        Dim selectedMonth As String = ComboBox3.SelectedItem.ToString()
        Dim daysOrRows As Integer

        Select Case selectionCriteria
            Case "15 days"
                daysOrRows = 15
            Case "15 rows"
                daysOrRows = 15
            Case "30 days"
                daysOrRows = 30
            Case "30 rows"
                daysOrRows = 30
            Case Else
                MessageBox.Show("Please select a valid option in ComboBox2.")
                Exit Sub
        End Select

        Dim monthNumber As Integer = DateTime.ParseExact(selectedMonth, "MMMM", Globalization.CultureInfo.InvariantCulture).Month
        Dim query As String

        If selectionCriteria.Contains("days") Then
            query = $"SELECT SUM(unit_hour) AS TotalUnitHours FROM attendance WHERE email = @Email AND MONTH(Date) = @Month AND Date >= CURDATE() - INTERVAL {daysOrRows} DAY;"
        Else
            query = $"SELECT SUM(unit_hour) AS TotalUnitHours FROM (SELECT unit_hour FROM attendance WHERE email = @Email AND MONTH(Date) = @Month ORDER BY Date DESC LIMIT {daysOrRows}) AS Subquery;"
        End If

        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"


        Using connection As New MySqlConnection(connectionString)
            Dim unitHourQuery As String = "SELECT unit_hour FROM userr WHERE email = @Email"
            Using unitHourCommand As New MySqlCommand(unitHourQuery, connection)
                unitHourCommand.Parameters.AddWithValue("@Email", selectedUserName)
                Try
                    connection.Open()
                    unitHour = Convert.ToInt32(unitHourCommand.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error fetching unit_hour: " & ex.Message)
                    Return
                End Try
            End Using
        End Using

        Using connection As New MySqlConnection(connectionString)
            Dim command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@Email", selectedUserName)
            command.Parameters.AddWithValue("@Month", monthNumber)

            Try
                connection.Open()
                Dim reader As MySqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    totalUnitHours = If(IsDBNull(reader("TotalUnitHours")), 0, Convert.ToInt32(reader("TotalUnitHours")))
                    TextBox2.Text = (totalUnitHours \ 60).ToString()
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading user data: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub CalculatePayroll()
        Dim hourlyRate As Decimal
        If Not Decimal.TryParse(TextBox1.Text, hourlyRate) Then
            MessageBox.Show("Invalid hourly rate.")
            Return
        End If

        Dim totalMinutesWorked As Integer
        If Integer.TryParse(TextBox2.Text, totalMinutesWorked) Then
            totalMinutesWorked = totalMinutesWorked * 60
        Else
            totalMinutesWorked = totalUnitHours
        End If

        Dim expectedMinutes As Integer = unitHour * 60
        Dim grossPay As Decimal = 0
        Dim netPay As Decimal = 0

        If totalMinutesWorked >= expectedMinutes Then
            TextBox3.Text = "No Absences"
            grossPay = hourlyRate * (totalMinutesWorked / 60)
            netPay = grossPay
        Else
            Dim minutesAbsent As Integer = expectedMinutes - totalMinutesWorked
            Dim hoursAbsent As Decimal = minutesAbsent / 60
            Dim absencePercentage As Decimal = (hoursAbsent / (expectedMinutes / 60)) * 100
            TextBox3.Text = $"{hoursAbsent.ToString("F2")} hours absent ({absencePercentage.ToString("F2")}% deduction)"
            grossPay = hourlyRate * (totalMinutesWorked / 60)
            netPay = grossPay - (hoursAbsent * hourlyRate)
        End If

        TextBox4.Text = grossPay.ToString("F2")
        TextBox5.Text = netPay.ToString("F2")
    End Sub


    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        CalculatePayroll()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim connStr As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim conn As New MySqlConnection(connStr)
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim selectionCriteria As String = ComboBox2.SelectedItem.ToString()
        Try
            conn.Open()

            Dim query As String = "INSERT INTO payroll (Date,unit_hour, rph, tc, absences,Days, gp, tp, email) VALUES (CURDATE(),@unit,@rph, @tc, @absences,@Days, @gp, @tp, @email)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@rph", TextBox1.Text)
            cmd.Parameters.AddWithValue("@unit", TextBox6.Text)
            cmd.Parameters.AddWithValue("@tc", TextBox2.Text)
            cmd.Parameters.AddWithValue("@absences", TextBox3.Text)
            cmd.Parameters.AddWithValue("@Days", selectionCriteria)
            cmd.Parameters.AddWithValue("@gp", TextBox4.Text)
            cmd.Parameters.AddWithValue("@tp", TextBox5.Text)
            cmd.Parameters.AddWithValue("@email", selectedUserName)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Payslip was successfully inserted!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub
End Class
=======
﻿Imports MySql.Data.MySqlClient

Public Class Dashboard4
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

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub LoadComboBox2Options(email As String, month As Integer)
        ComboBox2.Items.Clear()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT COUNT(*) FROM attendance WHERE email = @Email AND MONTH(Date) = @Month"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Email", email)
                command.Parameters.AddWithValue("@Month", month)

                Try
                    connection.Open()
                    Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())

                    If count >= 15 Then
                        ComboBox2.Items.Add("15 rows")
                    End If
                    If count >= 30 Then
                        ComboBox2.Items.Add("30 rows")
                    End If
                Catch ex As Exception
                    MessageBox.Show("Error loading ComboBox2 options: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub LoadComboBox3Options(email As String)
        ComboBox3.Items.Clear()
        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim query As String = "SELECT DISTINCT MONTH(Date) AS Month FROM attendance WHERE email = @Email ORDER BY Month"

        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                command.Parameters.AddWithValue("@Email", email)

                Try
                    connection.Open()
                    Dim reader As MySqlDataReader = command.ExecuteReader()
                    If reader.HasRows Then
                        While reader.Read()
                            Dim monthNumber As Integer = reader.GetInt32("Month")
                            If monthNumber >= 1 AndAlso monthNumber <= 12 Then
                                Dim monthName As String = New DateTime(1, monthNumber, 1).ToString("MMMM")
                                ComboBox3.Items.Add(monthName)
                            End If
                        End While
                    End If
                    reader.Close()
                Catch ex As Exception
                    MessageBox.Show("Error loading ComboBox3 options: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex <> -1 Then
            Dim selectedEmail As String = ComboBox1.SelectedItem.ToString()
            LoadComboBox3Options(selectedEmail)
            ComboBox2.Items.Clear()
            TextBox2.Clear()
        End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        LoadUserData()
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged
        If ComboBox3.SelectedIndex <> -1 AndAlso ComboBox1.SelectedIndex <> -1 Then
            Dim selectedEmail As String = ComboBox1.SelectedItem.ToString()
            Dim selectedMonthName As String = ComboBox3.SelectedItem.ToString()
            Dim monthNumber As Integer
            Try
                monthNumber = DateTime.ParseExact(selectedMonthName, "MMMM", Globalization.CultureInfo.InvariantCulture).Month
                LoadComboBox2Options(selectedEmail, monthNumber)
                TextBox2.Clear()
            Catch ex As Exception
                MessageBox.Show("Error parsing month: " & ex.Message)
            End Try
        End If
    End Sub

    Private totalUnitHours As Integer = 0
    Private unitHour As Integer = 0

    Private Sub LoadUserData()
        If ComboBox1.SelectedIndex = -1 Or ComboBox2.SelectedIndex = -1 Or ComboBox3.SelectedIndex = -1 Then
            Return
        End If

        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim selectionCriteria As String = ComboBox2.SelectedItem.ToString()
        Dim selectedMonth As String = ComboBox3.SelectedItem.ToString()
        Dim daysOrRows As Integer

        Select Case selectionCriteria
            Case "15 days"
                daysOrRows = 15
            Case "15 rows"
                daysOrRows = 15
            Case "30 days"
                daysOrRows = 30
            Case "30 rows"
                daysOrRows = 30
            Case Else
                MessageBox.Show("Please select a valid option in ComboBox2.")
                Exit Sub
        End Select

        Dim monthNumber As Integer = DateTime.ParseExact(selectedMonth, "MMMM", Globalization.CultureInfo.InvariantCulture).Month
        Dim query As String

        If selectionCriteria.Contains("days") Then
            query = $"SELECT SUM(unit_hour) AS TotalUnitHours FROM attendance WHERE email = @Email AND MONTH(Date) = @Month AND Date >= CURDATE() - INTERVAL {daysOrRows} DAY;"
        Else
            query = $"SELECT SUM(unit_hour) AS TotalUnitHours FROM (SELECT unit_hour FROM attendance WHERE email = @Email AND MONTH(Date) = @Month ORDER BY Date DESC LIMIT {daysOrRows}) AS Subquery;"
        End If

        Dim connectionString As String = "server=localhost;user=root;database=payroll1;port=3306"


        Using connection As New MySqlConnection(connectionString)
            Dim unitHourQuery As String = "SELECT unit_hour FROM userr WHERE email = @Email"
            Using unitHourCommand As New MySqlCommand(unitHourQuery, connection)
                unitHourCommand.Parameters.AddWithValue("@Email", selectedUserName)
                Try
                    connection.Open()
                    unitHour = Convert.ToInt32(unitHourCommand.ExecuteScalar())
                Catch ex As Exception
                    MessageBox.Show("Error fetching unit_hour: " & ex.Message)
                    Return
                End Try
            End Using
        End Using

        Using connection As New MySqlConnection(connectionString)
            Dim command As New MySqlCommand(query, connection)
            command.Parameters.AddWithValue("@Email", selectedUserName)
            command.Parameters.AddWithValue("@Month", monthNumber)

            Try
                connection.Open()
                Dim reader As MySqlDataReader = command.ExecuteReader()
                If reader.Read() Then
                    totalUnitHours = If(IsDBNull(reader("TotalUnitHours")), 0, Convert.ToInt32(reader("TotalUnitHours")))
                    TextBox2.Text = (totalUnitHours \ 60).ToString()
                End If
            Catch ex As Exception
                MessageBox.Show("Error loading user data: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub CalculatePayroll()
        Dim hourlyRate As Decimal
        If Not Decimal.TryParse(TextBox1.Text, hourlyRate) Then
            MessageBox.Show("Invalid hourly rate.")
            Return
        End If

        Dim totalMinutesWorked As Integer
        If Integer.TryParse(TextBox2.Text, totalMinutesWorked) Then
            totalMinutesWorked = totalMinutesWorked * 60
        Else
            totalMinutesWorked = totalUnitHours
        End If

        Dim expectedMinutes As Integer = unitHour * 60
        Dim grossPay As Decimal = 0
        Dim netPay As Decimal = 0

        If totalMinutesWorked >= expectedMinutes Then
            TextBox3.Text = "No Absences"
            grossPay = hourlyRate * (totalMinutesWorked / 60)
            netPay = grossPay
        Else
            Dim minutesAbsent As Integer = expectedMinutes - totalMinutesWorked
            Dim hoursAbsent As Decimal = minutesAbsent / 60
            Dim absencePercentage As Decimal = (hoursAbsent / (expectedMinutes / 60)) * 100
            TextBox3.Text = $"{hoursAbsent.ToString("F2")} hours absent ({absencePercentage.ToString("F2")}% deduction)"
            grossPay = hourlyRate * (totalMinutesWorked / 60)
            netPay = grossPay - (hoursAbsent * hourlyRate)
        End If

        TextBox4.Text = grossPay.ToString("F2")
        TextBox5.Text = netPay.ToString("F2")
    End Sub


    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        CalculatePayroll()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim connStr As String = "server=localhost;user=root;database=payroll1;port=3306"
        Dim conn As New MySqlConnection(connStr)
        Dim selectedUserName As String = ComboBox1.SelectedItem.ToString()
        Dim selectionCriteria As String = ComboBox2.SelectedItem.ToString()
        Try
            conn.Open()

            Dim query As String = "INSERT INTO payroll (Date,unit_hour, rph, tc, absences,Days, gp, tp, email) VALUES (CURDATE(),@unit,@rph, @tc, @absences,@Days, @gp, @tp, @email)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@rph", TextBox1.Text)
            cmd.Parameters.AddWithValue("@unit", TextBox6.Text)
            cmd.Parameters.AddWithValue("@tc", TextBox2.Text)
            cmd.Parameters.AddWithValue("@absences", TextBox3.Text)
            cmd.Parameters.AddWithValue("@Days", selectionCriteria)
            cmd.Parameters.AddWithValue("@gp", TextBox4.Text)
            cmd.Parameters.AddWithValue("@tp", TextBox5.Text)
            cmd.Parameters.AddWithValue("@email", selectedUserName)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Payslip was successfully inserted!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        TextBox6.Clear()
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub
End Class
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
