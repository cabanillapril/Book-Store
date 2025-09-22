'Author: April Anne C. Cabanilla
'CYS: BSCS 2A
'Subject: Object Oriented Programming
'Instructor: Sir Eddiemar Sinco
'This is a book store management program that stores information in a database
Public Class Form4
    ' Login
    Private UserCredentials As New Dictionary(Of String, String) From {
        {"admin", "admin"},
        {"", ""}
    }
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set the default password character to '*'
        txtPassword.PasswordChar = "*"
    End Sub

    Private Sub chkShow_CheckedChanged(sender As Object, e As EventArgs) Handles chkShow.CheckedChanged
        ' Toggle password visibility
        txtPassword.PasswordChar = If(chkShow.Checked, "", "*")
    End Sub

    ' User clicks login
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If String.IsNullOrEmpty(username) Or String.IsNullOrEmpty(password) Then
            MessageBox.Show("Please enter both username and password.", "Validation Error")
            Return
        End If

        ' Check against the hardcoded "database"
        If UserCredentials.ContainsKey(username) AndAlso UserCredentials(username) = password Then
            MessageBox.Show("Login successful!", "Success")
            Dim mainForm As New Form1()
            mainForm.Show()
            Me.Hide() ' Hide the login form
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed")
        End If
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close() ' Close the login form
    End Sub

    Private Sub Label6_Click(sender As Object, e As EventArgs) Handles Label6.Click
        ' Display the username and password information in a message box
        MessageBox.Show("Username: admin" & vbCrLf & "Password: admin", "Login Information")
    End Sub

End Class
