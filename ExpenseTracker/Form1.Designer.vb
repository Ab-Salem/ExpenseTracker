<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblName = New Label()
        txtName = New TextBox()
        lblAmount = New Label()
        txtAmount = New TextBox()
        btnAdd = New Button()
        btnRemove = New Button()
        btnClear = New Button()
        lvExpenses = New ListView()
        ColumnHeader1 = New ColumnHeader()
        ColumnHeader2 = New ColumnHeader()
        ColumnHeader3 = New ColumnHeader()
        ColumnHeader4 = New ColumnHeader()
        lblTotalText = New Label()
        lblTotalValue = New Label()
        btnExport = New Button()
        dtpDate = New DateTimePicker()
        cboCategory = New ComboBox()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' lblName
        ' 
        lblName.AutoSize = True
        lblName.Location = New Point(36, 33)
        lblName.Name = "lblName"
        lblName.Size = New Size(87, 15)
        lblName.TabIndex = 0
        lblName.Text = "Expense Name:"
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(129, 30)
        txtName.Name = "txtName"
        txtName.Size = New Size(121, 23)
        txtName.TabIndex = 1
        ' 
        ' lblAmount
        ' 
        lblAmount.AutoSize = True
        lblAmount.Location = New Point(69, 80)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(54, 15)
        lblAmount.TabIndex = 2
        lblAmount.Text = "Amount:"
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(129, 80)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(121, 23)
        txtAmount.TabIndex = 3
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(36, 245)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(86, 34)
        btnAdd.TabIndex = 4
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnRemove
        ' 
        btnRemove.Location = New Point(129, 245)
        btnRemove.Name = "btnRemove"
        btnRemove.Size = New Size(127, 34)
        btnRemove.TabIndex = 5
        btnRemove.Text = "Remove Selected"
        btnRemove.UseVisualStyleBackColor = True
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(262, 245)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(87, 34)
        btnClear.TabIndex = 6
        btnClear.Text = "Clear All"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' lvExpenses
        ' 
        lvExpenses.Columns.AddRange(New ColumnHeader() {ColumnHeader1, ColumnHeader2, ColumnHeader3, ColumnHeader4})
        lvExpenses.FullRowSelect = True
        lvExpenses.Location = New Point(560, 30)
        lvExpenses.Name = "lvExpenses"
        lvExpenses.Size = New Size(474, 284)
        lvExpenses.TabIndex = 7
        lvExpenses.UseCompatibleStateImageBehavior = False
        lvExpenses.View = View.Details
        ' 
        ' ColumnHeader1
        ' 
        ColumnHeader1.Text = "Name"
        ColumnHeader1.Width = 150
        ' 
        ' ColumnHeader2
        ' 
        ColumnHeader2.Text = "Amount"
        ColumnHeader2.Width = 100
        ' 
        ' ColumnHeader3
        ' 
        ColumnHeader3.Text = "Date"
        ColumnHeader3.Width = 100
        ' 
        ' ColumnHeader4
        ' 
        ColumnHeader4.Text = "Catagory"
        ColumnHeader4.Width = 120
        ' 
        ' lblTotalText
        ' 
        lblTotalText.AutoSize = True
        lblTotalText.Location = New Point(560, 349)
        lblTotalText.Name = "lblTotalText"
        lblTotalText.Size = New Size(36, 15)
        lblTotalText.TabIndex = 8
        lblTotalText.Text = "Total:"
        ' 
        ' lblTotalValue
        ' 
        lblTotalValue.AutoSize = True
        lblTotalValue.Location = New Point(602, 349)
        lblTotalValue.Name = "lblTotalValue"
        lblTotalValue.Size = New Size(34, 15)
        lblTotalValue.TabIndex = 9
        lblTotalValue.Text = "$0.00"
        ' 
        ' btnExport
        ' 
        btnExport.Location = New Point(919, 370)
        btnExport.Name = "btnExport"
        btnExport.Size = New Size(125, 34)
        btnExport.TabIndex = 10
        btnExport.Text = "Export Report"
        btnExport.UseVisualStyleBackColor = True
        ' 
        ' dtpDate
        ' 
        dtpDate.Location = New Point(50, 181)
        dtpDate.Name = "dtpDate"
        dtpDate.Size = New Size(200, 23)
        dtpDate.TabIndex = 11
        ' 
        ' cboCategory
        ' 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cboCategory.FormattingEnabled = True
        cboCategory.Items.AddRange(New Object() {"Food", "Gas", "Rent", "Utilites", "Entertainment", "Other"})
        cboCategory.Location = New Point(129, 127)
        cboCategory.Name = "cboCategory"
        cboCategory.Size = New Size(121, 23)
        cboCategory.TabIndex = 12
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(65, 127)
        Label1.Name = "Label1"
        Label1.Size = New Size(58, 15)
        Label1.TabIndex = 13
        Label1.Text = "Catagory:"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1056, 416)
        Controls.Add(Label1)
        Controls.Add(cboCategory)
        Controls.Add(dtpDate)
        Controls.Add(btnExport)
        Controls.Add(lblTotalValue)
        Controls.Add(lblTotalText)
        Controls.Add(lvExpenses)
        Controls.Add(btnClear)
        Controls.Add(btnRemove)
        Controls.Add(btnAdd)
        Controls.Add(txtAmount)
        Controls.Add(lblAmount)
        Controls.Add(txtName)
        Controls.Add(lblName)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblName As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents lvExpenses As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents lblTotalText As Label
    Friend WithEvents lblTotalValue As Label
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents btnExport As Button
    Friend WithEvents dtpDate As DateTimePicker
    Friend WithEvents cboCategory As ComboBox
    Friend WithEvents Label1 As Label

End Class
