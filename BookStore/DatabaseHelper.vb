Imports MySql.Data.MySqlClient

Public Class DatabaseHelper
    Private connectionString As String = "Server=localhost;Port=3306;Database=bookstore;Uid=bookstore_user;Pwd=password123;"

    ''' <summary>
    ''' Executes a query that does not return data (INSERT, UPDATE, DELETE).
    ''' </summary>
    ''' <param name="query">The SQL query to execute.</param>
    ''' <param name="parameters">A dictionary of parameter names and their corresponding values.</param>
    ''' <returns>True if the operation was successful, otherwise False.</returns>
    Public Function ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Boolean
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
                Return False
            Finally
                conn.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' Executes a query that returns data (SELECT).
    ''' </summary>
    ''' <param name="query">The SQL query to execute.</param>
    ''' <param name="parameters">A dictionary of parameter names and their corresponding values.</param>
    ''' <returns>A DataTable containing the result set.</returns>
    Public Function ExecuteQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim table As New DataTable()
        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(query, conn)
                If parameters IsNot Nothing Then
                    For Each param In parameters
                        cmd.Parameters.AddWithValue(param.Key, param.Value)
                    Next
                End If
                Dim adapter As New MySqlDataAdapter(cmd)
                adapter.Fill(table)
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            Finally
                conn.Close()
            End Try
        End Using
        Return table
    End Function
End Class