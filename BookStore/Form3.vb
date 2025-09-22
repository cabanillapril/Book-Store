'Author: April Anne C. Cabanilla
'CYS: BSCS 2A
'Subject: Object Oriented Programming
'Instructor: Sir Eddiemar Sinco
'This is a book store management program that stores information in a database
Public Class Form3
    ' Button controls for editing, deleting transactions
    Private WithEvents btnEdit As Button
    Private WithEvents btnDelete As Button
    ' Database helper instance
    Private dbHelper As New DatabaseHelper()

    ' Form load event handler to load transaction history
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTransactionHistory()
    End Sub

    ' Load transaction history from the database into the DataGridView
    Private Sub LoadTransactionHistory()
        Dim query As String = "SELECT * FROM Transactions"
        Dim transactionsTable As DataTable = dbHelper.ExecuteQuery(query)
        DataGridView1.DataSource = transactionsTable
    End Sub

    ' Record a new transaction in the database
    Private Sub BtnRecordTransaction_Click(sender As Object, e As EventArgs) Handles BtnRecordTransaction.Click
        ' Check if inputs are numeric
        If IsNumeric(txtCustomerID.Text) AndAlso IsNumeric(txtBookID.Text) AndAlso IsNumeric(txtQuantity.Text) AndAlso IsNumeric(txtPrice.Text) Then
            Dim query As String = "INSERT INTO Transactions (CustomerID, BookID, Quantity, Price, Date) VALUES (@CustomerID, @BookID, @Quantity, @Price, @Date)"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@CustomerID", txtCustomerID.Text},
                {"@BookID", txtBookID.Text},
                {"@Quantity", txtQuantity.Text},
                {"@Price", txtPrice.Text},
                {"@Date", DateTime.Now}
            }
            ' Execute the query
            If dbHelper.ExecuteNonQuery(query, parameters) Then
                MessageBox.Show("Transaction recorded successfully!", "Success")
                LoadTransactionHistory() ' Refresh transaction history
            Else
                MessageBox.Show("Failed to record transaction. Invalid input for Customer ID, Book ID, Quantity, or Price.", "Error")
            End If
        Else
            MessageBox.Show("Invalid input for Customer ID, Book ID, Quantity, or Price.", "Error")
        End If
    End Sub

    ' Edit an existing transaction
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id As Integer = Convert.ToInt32(selectedRow.Cells("ID").Value) ' Adjust the column name if necessary
            ' Check if inputs are numeric
            If IsNumeric(txtCustomerID.Text) AndAlso IsNumeric(txtBookID.Text) AndAlso IsNumeric(txtQuantity.Text) AndAlso IsNumeric(txtPrice.Text) Then
                Dim query As String = "UPDATE Transactions SET CustomerID=@CustomerID, BookID=@BookID, Quantity=@Quantity, Price=@Price WHERE ID=@ID"
                Dim parameters As New Dictionary(Of String, Object) From {
                    {"@CustomerID", txtCustomerID.Text},
                    {"@BookID", txtBookID.Text},
                    {"@Quantity", txtQuantity.Text},
                    {"@Price", txtPrice.Text},
                    {"@ID", id}
                }
                ' Execute the query
                If dbHelper.ExecuteNonQuery(query, parameters) Then
                    MessageBox.Show("Transaction updated successfully!", "Success")
                    LoadTransactionHistory() ' Refresh transaction history
                Else
                    MessageBox.Show("Failed to update transaction.", "Error")
                End If
            Else
                MessageBox.Show("Invalid input for Customer ID, Book ID, Quantity, or Price.", "Error")
            End If
        Else
            MessageBox.Show("No transaction selected for editing.", "Error")
        End If
    End Sub

    ' Delete a transaction from the database
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id As Integer = Convert.ToInt32(selectedRow.Cells("TransactionID").Value) ' Adjust the column name if needed
            Dim query As String = "DELETE FROM Transactions WHERE TransactionID=@TransactionID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@TransactionID", id}
            }

            ' Confirmation prompt before deletion
            Dim confirmation = MessageBox.Show($"Are you sure you want to delete transaction ID {id}?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirmation = DialogResult.Yes Then
                ' Execute the delete query
                If dbHelper.ExecuteNonQuery(query, parameters) Then
                    MessageBox.Show("Transaction deleted successfully!", "Success")
                    LoadTransactionHistory() ' Refresh transaction history
                Else
                    MessageBox.Show("Failed to delete transaction.", "Error")
                End If
            End If
        Else
            MessageBox.Show("No transaction selected for deletion.", "Error")
        End If
    End Sub

    ' Search transactions by customer ID or book ID
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchTerm As String = txtSearch.Text.Trim()
        If Not String.IsNullOrEmpty(searchTerm) Then
            SearchTransactions(searchTerm)
        Else
            LoadTransactionHistory()
        End If
    End Sub

    ' Function to search for transactions
    Private Sub SearchTransactions(searchTerm As String)
        Dim query As String = "SELECT * FROM Transactions WHERE CustomerID LIKE @Search OR BookID LIKE @Search"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@Search", "%" & searchTerm & "%"}
        }
        Dim searchResults As DataTable = dbHelper.ExecuteQuery(query, parameters)
        DataGridView1.DataSource = searchResults
    End Sub

    ' View transaction history (currently shows a message)
    Private Sub btnViewHistory_Click(sender As Object, e As EventArgs) Handles btnViewHistory.Click
        MessageBox.Show("Transaction history is not available at this moment.", "Information")
    End Sub

    ' Navigate to customers management form
    Private Sub btnCustomers_Click(sender As Object, e As EventArgs) Handles btnCustomers.Click
        Dim customersForm As New Form2()
        customersForm.Show()
    End Sub

    ' Navigate to books management form
    Private Sub btnBooks_Click(sender As Object, e As EventArgs) Handles btnBooks.Click
        Dim booksForm As New Form1()
        booksForm.Show()
    End Sub

    ' Handle selecting a transaction in the DataGridView
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            If selectedRow IsNot Nothing Then
                ' Populate the form fields with the selected transaction's details
                txtCustomerID.Text = selectedRow.Cells("CustomerID").Value.ToString()
                txtBookID.Text = selectedRow.Cells("BookID").Value.ToString()
                txtQuantity.Text = selectedRow.Cells("Quantity").Value.ToString()
                txtPrice.Text = selectedRow.Cells("Price").Value.ToString()
            End If
        End If
    End Sub

    ' Delete transaction with a confirmation prompt
    Private Sub btnDel_Click(sender As Object, e As EventArgs) Handles btnDel.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id As Integer = Convert.ToInt32(selectedRow.Cells("TransactionID").Value) ' Adjust the column name if needed
            Dim query As String = "DELETE FROM Transactions WHERE TransactionID=@TransactionID"
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@TransactionID", id}
            }

            ' Confirmation prompt before deletion
            Dim confirmation = MessageBox.Show($"Are you sure you want to delete transaction ID {id}?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirmation = DialogResult.Yes Then
                ' Execute the delete query
                If dbHelper.ExecuteNonQuery(query, parameters) Then
                    MessageBox.Show("Transaction deleted successfully!", "Success")
                    LoadTransactionHistory() ' Refresh transaction history
                Else
                    MessageBox.Show("Failed to delete transaction.", "Error")
                End If
            End If
        Else
            MessageBox.Show("No transaction selected for deletion.", "Error")
        End If
    End Sub

End Class
