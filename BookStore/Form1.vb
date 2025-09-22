'Author: April Anne C. Cabanilla
'CYS: BSCS 2A
'Subject: Object Oriented Programming
'Instructor: Sir Eddiemar Sinco
'This is a book store management program that stores information in a database
Public Class Form1
    ' Database helper instance
    Private dbHelper As New DatabaseHelper()

    ' Load books when the form is loaded
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBooks()
    End Sub

    ' Load books from the database into the DataGridView
    Private Sub LoadBooks()
        Dim query As String = "SELECT * FROM Books"
        Dim booksTable As DataTable = dbHelper.ExecuteQuery(query)
        DataGridView1.DataSource = booksTable
    End Sub

    ' Add a new book to the database
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' Ensure that price and stock are numeric
        If IsNumeric(txtPrice.Text) AndAlso IsNumeric(txtStock.Text) Then
            ' SQL query to insert a new book
            Dim query As String = "INSERT INTO Books (Title, Author, ISBN, Price, Stock) VALUES (@Title, @Author, @ISBN, @Price, @Stock)"
            ' Parameters for the query
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@Title", txtTitle.Text},
                {"@Author", txtAuthor.Text},
                {"@ISBN", txtISBN.Text},
                {"@Price", txtPrice.Text},
                {"@Stock", txtStock.Text}
            }
            ' Execute the query
            If dbHelper.ExecuteNonQuery(query, parameters) Then
                MessageBox.Show("Book added successfully!", "Success")
                LoadBooks() ' Refresh the book list
            Else
                MessageBox.Show("Failed to add book.", "Error")
            End If
        Else
            MessageBox.Show("Invalid input for price or stock.", "Error")
        End If
    End Sub

    ' Edit an existing book's information
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id As Integer = Convert.ToInt32(selectedRow.Cells("BookID")?.Value)
            If IsNumeric(txtPrice.Text) AndAlso IsNumeric(txtStock.Text) Then
                ' SQL query to update book details
                Dim query As String = "UPDATE Books SET Title=@Title, Author=@Author, ISBN=@ISBN, Price=@Price, Stock=@Stock WHERE BookID=@BookID"
                ' Parameters for the query
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@Title", txtTitle.Text},
                    {"@Author", txtAuthor.Text},
                    {"@ISBN", txtISBN.Text},
                    {"@Price", txtPrice.Text},
                    {"@Stock", txtStock.Text},
                    {"@BookID", id}
                }
                ' Execute the query
                If dbHelper.ExecuteNonQuery(query, parameters) Then
                    MessageBox.Show("Book updated successfully!", "Success")
                    LoadBooks() ' Refresh the book list
                Else
                    MessageBox.Show("Failed to update book.", "Error")
                End If
            Else
                MessageBox.Show("Invalid input for price or stock.", "Error")
            End If
        Else
            MessageBox.Show("Please select a book to edit.", "Error")
        End If
    End Sub

    ' Delete an existing book from the database
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id As Integer = Convert.ToInt32(selectedRow.Cells("BookID").Value)
            ' SQL query to delete a book
            Dim query As String = "DELETE FROM Books WHERE BookID=@BookID"
            ' Parameters for the query
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@BookID", id}
            }
            ' Execute the query
            If dbHelper.ExecuteNonQuery(query, parameters) Then
                MessageBox.Show("Book deleted successfully!", "Success")
                LoadBooks() ' Refresh the book list
            Else
                MessageBox.Show("Failed to delete book.", "Error")
            End If
        Else
            MessageBox.Show("Please select a book to delete.", "Error")
        End If
    End Sub

    ' Navigate to the customers form
    Private Sub btnCustomers_Click(sender As Object, e As EventArgs) Handles btnCustomers.Click
        Dim customerForm As New Form2()
        customerForm.Show()
    End Sub

    ' Navigate to the transactions form
    Private Sub btnTransactions_Click(sender As Object, e As EventArgs) Handles btnTransactions.Click
        Dim transactionForm As New Form3()
        transactionForm.Show()
    End Sub

    ' Search books by title or author
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchTerm As String = txtSearch.Text.Trim()
        If Not String.IsNullOrEmpty(searchTerm) Then
            SearchBooks(searchTerm)
        Else
            LoadBooks() ' Reload the books list if the search term is empty
        End If
    End Sub

    ' Search function for books
    Private Sub SearchBooks(searchTerm As String)
        Dim query As String = "SELECT * FROM Books WHERE Title LIKE @Search OR Author LIKE @Search"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@Search", "%" & searchTerm & "%"}
        }
        Dim searchResults As DataTable = dbHelper.ExecuteQuery(query, parameters)
        DataGridView1.DataSource = searchResults ' Display search results in the DataGridView
    End Sub

    ' Refresh the book list
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadBooks()
    End Sub

    ' Reset BookIDs by assigning new numbers based on the current order
    Private Sub ResetBookIDs()
        Dim query As String = "UPDATE Books SET BookID = (SELECT ROW_NUMBER() OVER (ORDER BY BookID) FROM Books AS Temp)"
        If dbHelper.ExecuteNonQuery(query) Then
            MessageBox.Show("Book IDs reset successfully!", "Success")
            LoadBooks() ' Reload the book data
        Else
            MessageBox.Show("Failed to reset Book IDs.", "Error")
        End If
    End Sub

    ' Event to handle selecting a book in the DataGridView
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            If selectedRow IsNot Nothing Then
                ' Assign values from the selected row to the textboxes
                txtTitle.Text = selectedRow.Cells("Title").Value.ToString()
                txtAuthor.Text = selectedRow.Cells("Author").Value.ToString()
                txtISBN.Text = selectedRow.Cells("ISBN").Value.ToString()
                txtPrice.Text = selectedRow.Cells("Price").Value.ToString()
                txtStock.Text = selectedRow.Cells("Stock").Value.ToString()
            End If
        End If
    End Sub

End Class
