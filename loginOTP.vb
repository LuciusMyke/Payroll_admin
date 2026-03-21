<<<<<<< HEAD
﻿Imports System.Net
Imports System.Net.Mail
Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Public Class loginOTP

    Dim otp As String
    Dim senderEmail As String = "rollpay075@gmail.com"
    Dim senderPassword As String = "jnqh wsvz hpmn eiao"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtOTP.Visible = False
        btnVerifyOTP.Visible = False
    End Sub

    Private Sub btnCreateAccount_Click(sender As Object, e As EventArgs) Handles btnCreateAccount.Click

        otp = GenerateOTP()


        Dim recipientEmail As String = txtEmail.Text.Trim()
        Dim subject As String = "Your OTP"
        Dim body As String = "Your OTP is: " & otp
        If SendEmail(senderEmail, recipientEmail, subject, body) Then
            txtOTP.Visible = True
            btnVerifyOTP.Visible = True

            MessageBox.Show("OTP has been sent to your email.")
        Else
            MessageBox.Show("Failed to send OTP. Please try again.")
        End If
    End Sub

    Private Sub btnVerifyOTP_Click(sender As Object, e As EventArgs) Handles btnVerifyOTP.Click

        If txtOTP.Text = otp Then
            MessageBox.Show("OTP matched. Login successfully!")

            SaveAccount(txtEmail.Text.Trim())
        Else
            MessageBox.Show("OTP didn't match. Please try again.")
        End If
    End Sub

    Function GenerateOTP() As String
        Dim otp As String = ""
        Dim random As New Random()
        For i As Integer = 1 To 6
            otp &= random.Next(0, 9).ToString()
        Next
        Return otp
    End Function

    Function SendEmail(ByVal senderEmail As String, ByVal recipientEmail As String, ByVal subject As String, ByVal body As String) As Boolean
        Try
            Dim smtpServer As String = "smtp.gmail.com"
            Dim smtpPort As Integer = 587

            Dim client As New SmtpClient(smtpServer, smtpPort)
            client.EnableSsl = True
            client.Credentials = New NetworkCredential(senderEmail, senderPassword)

            Dim mail As New MailMessage(senderEmail, recipientEmail, subject, body)
            client.Send(mail)
            Console.WriteLine("Email sent successfully.")
            Return True
        Catch ex As Exception
            MessageBox.Show("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function

    Sub SaveAccount(ByVal email As String)
        Dashboard.Show()
    End Sub


    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged

    End Sub
End Class
=======
﻿Imports System.Net
Imports System.Net.Mail
Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text
Public Class loginOTP

    Dim otp As String
    Dim senderEmail As String = "rollpay075@gmail.com"
    Dim senderPassword As String = "jnqh wsvz hpmn eiao"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtOTP.Visible = False
        btnVerifyOTP.Visible = False
    End Sub

    Private Sub btnCreateAccount_Click(sender As Object, e As EventArgs) Handles btnCreateAccount.Click

        otp = GenerateOTP()


        Dim recipientEmail As String = txtEmail.Text.Trim()
        Dim subject As String = "Your OTP"
        Dim body As String = "Your OTP is: " & otp
        If SendEmail(senderEmail, recipientEmail, subject, body) Then
            txtOTP.Visible = True
            btnVerifyOTP.Visible = True

            MessageBox.Show("OTP has been sent to your email.")
        Else
            MessageBox.Show("Failed to send OTP. Please try again.")
        End If
    End Sub

    Private Sub btnVerifyOTP_Click(sender As Object, e As EventArgs) Handles btnVerifyOTP.Click

        If txtOTP.Text = otp Then
            MessageBox.Show("OTP matched. Login successfully!")

            SaveAccount(txtEmail.Text.Trim())
        Else
            MessageBox.Show("OTP didn't match. Please try again.")
        End If
    End Sub

    Function GenerateOTP() As String
        Dim otp As String = ""
        Dim random As New Random()
        For i As Integer = 1 To 6
            otp &= random.Next(0, 9).ToString()
        Next
        Return otp
    End Function

    Function SendEmail(ByVal senderEmail As String, ByVal recipientEmail As String, ByVal subject As String, ByVal body As String) As Boolean
        Try
            Dim smtpServer As String = "smtp.gmail.com"
            Dim smtpPort As Integer = 587

            Dim client As New SmtpClient(smtpServer, smtpPort)
            client.EnableSsl = True
            client.Credentials = New NetworkCredential(senderEmail, senderPassword)

            Dim mail As New MailMessage(senderEmail, recipientEmail, subject, body)
            client.Send(mail)
            Console.WriteLine("Email sent successfully.")
            Return True
        Catch ex As Exception
            MessageBox.Show("Error sending email: " & ex.Message)
            Return False
        End Try
    End Function

    Sub SaveAccount(ByVal email As String)
        Dashboard.Show()
    End Sub


    Private Sub txtEmail_TextChanged(sender As Object, e As EventArgs) Handles txtEmail.TextChanged

    End Sub
End Class
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
