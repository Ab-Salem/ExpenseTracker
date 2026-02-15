Option Strict On
Option Explicit On

Imports System.Globalization
Imports System.IO
Imports System.Text

Public Class Form1

    Private total As Decimal = 0D
    Private ReadOnly filePath As String =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                     "ExpenseTracker", "expenses.csv")

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lvExpenses.View = View.Details
        lvExpenses.FullRowSelect = True
        lvExpenses.GridLines = True

        If lvExpenses.Columns.Count = 0 Then
            lvExpenses.Columns.Add("Date", 100)
            lvExpenses.Columns.Add("Category", 120)
            lvExpenses.Columns.Add("Name", 220)
            lvExpenses.Columns.Add("Amount", 100)
        End If


        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        If cboCategory.Items.Count = 0 Then
            cboCategory.Items.AddRange(New Object() {"Food", "Gas", "Rent", "Utilities", "Entertainment", "Other"})
        End If
        cboCategory.SelectedIndex = 0

        dtpDate.Value = Date.Today


        LoadExpensesFromCsv()

        UpdateTotalLabel()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim expenseName As String = txtName.Text.Trim()
        If expenseName = "" Then
            MessageBox.Show("Please enter an expense name.")
            txtName.Focus()
            Return
        End If

        Dim amount As Decimal
        If Not Decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, amount) Then
            MessageBox.Show("Please enter a valid amount (e.g., 12.50).")
            txtAmount.Focus()
            Return
        End If
        If amount < 0D Then
            MessageBox.Show("Amount cannot be negative.")
            txtAmount.Focus()
            Return
        End If

        Dim expenseDate As Date = dtpDate.Value.Date
        Dim category As String = If(cboCategory.SelectedItem IsNot Nothing, cboCategory.SelectedItem.ToString(), "Other")

        AddExpenseToList(expenseDate, category, expenseName, amount)

        txtName.Clear()
        txtAmount.Clear()
        txtName.Focus()
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If lvExpenses.SelectedItems.Count = 0 Then
            MessageBox.Show("Select an expense to remove.")
            Return
        End If

        Dim selected As ListViewItem = lvExpenses.SelectedItems(0)
        Dim amount As Decimal = CDec(selected.Tag)

        total -= amount
        lvExpenses.Items.Remove(selected)
        UpdateTotalLabel()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lvExpenses.Items.Clear()
        total = 0D
        UpdateTotalLabel()
    End Sub


    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Using sfd As New SaveFileDialog()
            sfd.Title = "Export Expense Report"
            sfd.Filter = "CSV (*.csv)|*.csv"
            sfd.FileName = "expense_report.csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Try
                    ExportReportToCsv(sfd.FileName)
                    MessageBox.Show("Exported successfully.")
                Catch ex As Exception
                    MessageBox.Show("Export failed: " & ex.Message)
                End Try
            End If
        End Using
    End Sub


    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Try
            SaveExpensesToCsv()
        Catch ex As Exception
            MessageBox.Show("Could not save expenses: " & ex.Message)
        End Try
    End Sub



    Private Sub AddExpenseToList(expenseDate As Date, category As String, name As String, amount As Decimal)
        Dim item As New ListViewItem(expenseDate.ToShortDateString())
        item.SubItems.Add(category)
        item.SubItems.Add(name)
        item.SubItems.Add(amount.ToString("C2"))
        item.Tag = amount ' store raw Decimal for accurate totals

        lvExpenses.Items.Add(item)

        total += amount
        UpdateTotalLabel()
    End Sub

    Private Sub UpdateTotalLabel()
        lblTotalValue.Text = total.ToString("C2")
    End Sub

    ' =========================
    ' CSV Save/Load
    ' Format: Date,Category,Name,Amount
    ' Date stored as yyyy-MM-dd for stability
    ' =========================

    Private Sub EnsureFolderExists()
        Dim dir As String = Path.GetDirectoryName(filePath)
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If
    End Sub

    Private Sub SaveExpensesToCsv()
        EnsureFolderExists()

        Using sw As New StreamWriter(filePath, False, Encoding.UTF8)
            sw.WriteLine("Date,Category,Name,Amount")

            For Each item As ListViewItem In lvExpenses.Items
                Dim d As String = Date.Parse(item.SubItems(0).Text).ToString("yyyy-MM-dd")
                Dim cat As String = EscapeCsv(item.SubItems(1).Text)
                Dim nm As String = EscapeCsv(item.SubItems(2).Text)
                Dim amt As Decimal = CDec(item.Tag)

                sw.WriteLine(String.Join(",", d, cat, nm, amt.ToString(CultureInfo.InvariantCulture)))
            Next
        End Using
    End Sub

    Private Sub LoadExpensesFromCsv()
        lvExpenses.Items.Clear()
        total = 0D

        If Not File.Exists(filePath) Then Return

        Dim lines() As String = File.ReadAllLines(filePath, Encoding.UTF8)
        If lines.Length <= 1 Then Return ' only header

        For i As Integer = 1 To lines.Length - 1
            Dim line As String = lines(i).Trim()
            If line = "" Then Continue For

            Dim parts As List(Of String) = ParseCsvLine(line)
            If parts.Count < 4 Then Continue For

            Dim d As Date
            If Not Date.TryParseExact(parts(0), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, d) Then
                Continue For
            End If

            Dim cat As String = parts(1)
            Dim nm As String = parts(2)

            Dim amt As Decimal
            If Not Decimal.TryParse(parts(3), NumberStyles.Number, CultureInfo.InvariantCulture, amt) Then
                Continue For
            End If

            AddExpenseToList(d, cat, nm, amt)
        Next
    End Sub

    Private Sub ExportReportToCsv(exportPath As String)
        Using sw As New StreamWriter(exportPath, False, Encoding.UTF8)
            sw.WriteLine("Date,Category,Name,Amount")

            For Each item As ListViewItem In lvExpenses.Items
                Dim d As String = Date.Parse(item.SubItems(0).Text).ToString("yyyy-MM-dd")
                Dim cat As String = EscapeCsv(item.SubItems(1).Text)
                Dim nm As String = EscapeCsv(item.SubItems(2).Text)
                Dim amt As Decimal = CDec(item.Tag)

                sw.WriteLine(String.Join(",", d, cat, nm, amt.ToString(CultureInfo.InvariantCulture)))
            Next

            sw.WriteLine()
            sw.WriteLine("TOTAL,,," & total.ToString(CultureInfo.InvariantCulture))
        End Using
    End Sub

    ' CSV utilities (supports commas/quotes)


    Private Function EscapeCsv(value As String) As String
        If value.Contains("""") Then value = value.Replace("""", """""")
        If value.Contains(",") OrElse value.Contains("""") OrElse value.Contains(vbCr) OrElse value.Contains(vbLf) Then
            Return """" & value & """"
        End If
        Return value
    End Function

    Private Function ParseCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim sb As New StringBuilder()
        Dim inQuotes As Boolean = False

        For i As Integer = 0 To line.Length - 1
            Dim ch As Char = line(i)

            If ch = """"c Then
                If inQuotes AndAlso i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                    sb.Append(""""c) ' escaped quote
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf ch = ","c AndAlso Not inQuotes Then
                result.Add(sb.ToString())
                sb.Clear()
            Else
                sb.Append(ch)
            End If
        Next

        result.Add(sb.ToString())
        Return result
    End Function

End Class
