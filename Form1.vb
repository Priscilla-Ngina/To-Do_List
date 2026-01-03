Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As New MySqlConnection(
    "Server=127.0.0.1;Port=3306;Database=to_dolist_db;Uid=root;Pwd=Priscilla@Ngina;")

    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As New DataTable

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTasks()
    End Sub


    Private Sub LoadTasks()
        Try
            conn.Open()
            dt.Clear()

            da = New MySqlDataAdapter("SELECT * FROM Tasks", conn)
            da.Fill(dt)

            ListBox1.Items.Clear()
            For Each row As DataRow In dt.Rows
                ListBox1.Items.Add(row("Task").ToString())
            Next

            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub


    Private Sub BtnAdd_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Please enter a task.")
            Exit Sub
        End If

        Try
            conn.Open()
            cmd = New MySqlCommand(
                "INSERT INTO tasks (task) VALUES (@task)", conn)
            cmd.Parameters.AddWithValue("@task", TextBox1.Text)
            cmd.ExecuteNonQuery()
            conn.Close()

            TextBox1.Clear()
            TextBox1.Focus()
            LoadTasks()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub BtnEdit_Click(sender As Object, e As EventArgs) Handles BtnEdit.Click
        If ListBox1.SelectedIndex = -1 Then
            MessageBox.Show("Select a task to update.")
            Exit Sub
        End If

        If TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Task cannot be empty.")
            Exit Sub
        End If

        Try
            Dim id As Integer = dt.Rows(ListBox1.SelectedIndex)("ID")

            conn.Open()
            cmd = New MySqlCommand(
                "UPDATE Tasks SET Task=@task WHERE ID=@id", conn)
            cmd.Parameters.AddWithValue("@task", TextBox1.Text)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
            conn.Close()

            TextBox1.Clear()
            ListBox1.ClearSelected()
            LoadTasks()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        If ListBox1.SelectedIndex = -1 Then
            MessageBox.Show("Select a task to delete.")
            Exit Sub
        End If

        Try
            Dim id As Integer = dt.Rows(ListBox1.SelectedIndex)("ID")

            conn.Open()
            cmd = New MySqlCommand(
                "DELETE FROM Tasks WHERE ID=@id", conn)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.ExecuteNonQuery()
            conn.Close()

            TextBox1.Clear()
            ListBox1.ClearSelected()
            LoadTasks()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListBox1.SelectedIndexChanged
        If ListBox1.SelectedIndex <> -1 Then
            TextBox1.Text = ListBox1.SelectedItem.ToString()
        End If

    End Sub
End Class
