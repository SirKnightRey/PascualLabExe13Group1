Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Public Class Form1

    Dim conn As New MySqlConnection("server=localhost;user id=root;password=;database=employee_db;")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Dim query As String = "SELECT id, name, position, salary, department FROM employees WHERE is_deleted = 0"
            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvEmployees.DataSource = table
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtName.Text = "" Or txtPosition.Text = "" Or txtSalary.Text = "" Or txtDepartment.Text = "" Then
            MessageBox.Show("All fields are required!")
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "INSERT INTO employees (name, position, salary, department) 
                                   VALUES (@name, @position, @salary, @department)"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@position", txtPosition.Text)
            cmd.Parameters.AddWithValue("@salary", txtSalary.Text)
            cmd.Parameters.AddWithValue("@department", txtDepartment.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Employee Added Successfully!")

            LoadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub dgvEmployees_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvEmployees.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvEmployees.Rows(e.RowIndex)

            lblSelectedID.Text = row.Cells("id").Value.ToString()
            txtName.Text = row.Cells("name").Value.ToString()
            txtPosition.Text = row.Cells("position").Value.ToString()
            txtSalary.Text = row.Cells("salary").Value.ToString()
            txtDepartment.Text = row.Cells("department").Value.ToString()
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If lblSelectedID.Text = "" Then
            MessageBox.Show("Select a record first!")
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "UPDATE employees SET 
                                   name=@name, position=@position, salary=@salary, department=@department
                                   WHERE id=@id"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", lblSelectedID.Text)
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@position", txtPosition.Text)
            cmd.Parameters.AddWithValue("@salary", txtSalary.Text)
            cmd.Parameters.AddWithValue("@department", txtDepartment.Text)

            cmd.ExecuteNonQuery()
            MessageBox.Show("Record Updated Successfully!")

            LoadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If lblSelectedID.Text = "" Then
            MessageBox.Show("Select a record to delete!")
            Exit Sub
        End If

        If MessageBox.Show("Are you sure you want to delete this employee?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.No Then
            Exit Sub
        End If

        Try
            conn.Open()
            Dim query As String = "UPDATE employees SET is_deleted = 1 WHERE id = @id"
            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@id", lblSelectedID.Text)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Employee Deleted Successfully!")
            LoadData()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        Dim query As String = "SELECT id, name, position, salary, department 
                               FROM employees 
                               WHERE name LIKE @name AND is_deleted = 0"

        Dim adapter As New MySqlDataAdapter(query, conn)
        adapter.SelectCommand.Parameters.AddWithValue("@name", "%" & txtSearch.Text & "%")

        Dim table As New DataTable()
        adapter.Fill(table)

        dgvEmployees.DataSource = table
    End Sub

End Class
