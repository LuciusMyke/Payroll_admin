<<<<<<< HEAD
﻿Public Class Dashboard2
    Public Shared d As Integer
    Public Shared f As String
    Public Shared m As String
    Public Shared n As String
    Public Shared l As String
    Public Shared a As String
    Public Shared c As Integer
    Public Shared e As String
    Public Shared p As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dashboard3.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click


        d = TextBox9.Text
        f = TextBox1.Text
        m = TextBox2.Text
        l = TextBox3.Text
        a = TextBox4.Text
        c = TextBox5.Text
        p = TextBox7.Text
        Verify.Show()
        Me.Hide()

    End Sub

    Private Sub GroupBox3_Enter(sender As Object, e As EventArgs) Handles GroupBox3.Enter

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub
=======
﻿Public Class Dashboard2
    Public Shared d As Integer
    Public Shared f As String
    Public Shared m As String
    Public Shared n As String
    Public Shared l As String
    Public Shared a As String
    Public Shared c As Integer
    Public Shared e As String
    Public Shared p As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dashboard3.Show()
        Me.Hide()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dashboard4.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dashboard5.Show()
        Me.Hide()
    End Sub

    Private Sub GroupBox1_Enter(sender As Object, e As EventArgs) Handles GroupBox1.Enter

    End Sub

    Private Sub GroupBox2_Enter(sender As Object, e As EventArgs) Handles GroupBox2.Enter

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click


        d = TextBox9.Text
        f = TextBox1.Text
        m = TextBox2.Text
        l = TextBox3.Text
        a = TextBox4.Text
        c = TextBox5.Text
        p = TextBox7.Text
        Verify.Show()
        Me.Hide()

    End Sub

    Private Sub GroupBox3_Enter(sender As Object, e As EventArgs) Handles GroupBox3.Enter

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim loginForm As New Login()
        loginForm.Show()
        Me.Close()
    End Sub
>>>>>>> 019ad614fb6f6bd2c7c4bca7cf0f05a806fd1958
End Class