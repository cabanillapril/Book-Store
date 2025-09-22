'Author: April Anne C. Cabanilla
'CYS: BSCS 2A
'Subject: Object Oriented Programming
'Instructor: Sir Eddiemar Sinco
'This is a book store management program that stores information in a database
Public Class Form2
    ' Database helper instance
    Private dbHelper As New DatabaseHelper()

    ' Load customers data when the form is loaded
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomersData()
    End Sub

    ' Load customer data from the database into the DataGridView
    Private Sub LoadCustomersData()
        Dim query As String = "SELECT * FROM Customers"
        Dim customersTable As DataTable = dbHelper.ExecuteQuery(query)
        DataGridView1.DataSource = customersTable
    End Sub

    ' Add a new customer to the database
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        ' SQL query to insert a new customer
        Dim query = "INSERT INTO Customers (FullName, ContactNumber, Address) VALUES (@Name, @Contact, @Address)"
        ' Parameters for the query
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@Name", txtName.Text},
            {"@Contact", txtContact.Text},
            {"@Address", txtAddress.Text}
        }
        ' Execute the query
        If dbHelper.ExecuteNonQuery(query, parameters) Then
            MessageBox.Show("Customer added successfully!", "Success")
            LoadCustomersData() ' Refresh the customer list
        Else
            MessageBox.Show("Failed to add customer.", "Error")
        End If
    End Sub

    ' Edit an existing customer's information
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim selectedRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id = Convert.ToInt32(selectedRow.Cells("CustomerID").Value)  ' Ensure you use the correct column name here
            ' SQL query to update customer details
            Dim query = "UPDATE Customers SET FullName=@Name, ContactNumber=@Contact, Address=@Address WHERE CustomerID=@CustomerID"
            ' Parameters for the query
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@Name", txtName.Text},
                {"@Contact", txtContact.Text},
                {"@Address", txtAddress.Text},
                {"@CustomerID", id}
            }
            ' Execute the query
            If dbHelper.ExecuteNonQuery(query, parameters) Then
                MessageBox.Show("Customer updated successfully!", "Success")
                LoadCustomersData() ' Refresh the customer list
            Else
                MessageBox.Show("Failed to update customer.", "Error")
            End If
        End If
    End Sub

    ' Delete an existing customer from the database
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim selectedRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            Dim id = Convert.ToInt32(selectedRow.Cells("CustomerID").Value)  ' Ensure you use the correct column name here
            ' SQL query to delete a customer
            Dim query = "DELETE FROM Customers WHERE CustomerID=@CustomerID"
            ' Parameters for the query
            Dim parameters As New Dictionary(Of String, Object) From {
                {"@CustomerID", id}
            }
            ' Execute the query
            If dbHelper.ExecuteNonQuery(query, parameters) Then
                MessageBox.Show("Customer deleted successfully!", "Success")
                LoadCustomersData() ' Refresh the customer list
            Else
                MessageBox.Show("Failed to delete customer.", "Error")
            End If
        End If
    End Sub

    ' Search customers by full name, contact number, or address
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchTerm As String = txtSearch.Text.Trim()
        If Not String.IsNullOrEmpty(searchTerm) Then
            SearchCustomers(searchTerm)
        Else
            LoadCustomersData()
        End If
    End Sub

    ' Search function for customers
    Private Sub SearchCustomers(searchTerm As String)
        Dim query As String = "SELECT * FROM Customers WHERE FullName LIKE @Search OR ContactNumber LIKE @Search OR Address LIKE @Search"
        Dim parameters As New Dictionary(Of String, Object) From {
            {"@Search", "%" & searchTerm & "%"}
        }
        Dim searchResults As DataTable = dbHelper.ExecuteQuery(query, parameters)
        DataGridView1.DataSource = searchResults ' Display search results in the DataGridView
    End Sub

    ' Refresh the customer list
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadCustomersData()
    End Sub

    ' Handle the selection of a customer in the DataGridView
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            If selectedRow IsNot Nothing Then
                ' Fill in the selected customer's details into the textboxes
                txtName.Text = selectedRow.Cells("FullName").Value.ToString()
                txtContact.Text = selectedRow.Cells("ContactNumber").Value.ToString()
                txtAddress.Text = selectedRow.Cells("Address").Value.ToString()
            End If
        End If
    End Sub

    ' Navigate to the books form
    Private Sub btnBooks_Click(sender As Object, e As EventArgs) Handles btnBooks.Click
        Dim booksForm As New Form1()
        booksForm.Show()
    End Sub

    ' Navigate to the transactions form
    Private Sub btnTransactions_Click(sender As Object, e As EventArgs) Handles btnTransactions.Click
        Dim transactionForm As New Form3()
        transactionForm.Show()
    End Sub
End Class
