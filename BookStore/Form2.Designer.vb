<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label8 = New Label()
        DataGridView1 = New DataGridView()
        txtContact = New TextBox()
        Label2 = New Label()
        txtName = New TextBox()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        btnTransactions = New Button()
        btnCustomers = New Button()
        btnBooks = New Button()
        PictureBox1 = New PictureBox()
        txtAddress = New TextBox()
        Panel1 = New Panel()
        Label5 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btnRefresh = New Button()
        txtSearch = New TextBox()
        btnSearch = New Button()
        btnDelete = New Button()
        btnUpdate = New Button()
        btnAdd = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Trebuchet MS", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.Desktop
        Label8.Location = New Point(650, 16)
        Label8.Name = "Label8"
        Label8.Size = New Size(208, 49)
        Label8.TabIndex = 36
        Label8.Text = "Customers"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(327, 438)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(893, 204)
        DataGridView1.TabIndex = 35
        ' 
        ' txtContact
        ' 
        txtContact.Location = New Point(327, 186)
        txtContact.Name = "txtContact"
        txtContact.Size = New Size(893, 31)
        txtContact.TabIndex = 29
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(327, 69)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 23)
        Label2.TabIndex = 25
        ' 
        ' txtName
        ' 
        txtName.Location = New Point(327, 97)
        txtName.Name = "txtName"
        txtName.Size = New Size(893, 31)
        txtName.TabIndex = 21
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = My.Resources.Resources.PngItem_2434197
        PictureBox4.Location = New Point(27, 398)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(49, 31)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 8
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources.PngItem_6505116
        PictureBox5.Location = New Point(27, 453)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(49, 31)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 7
        PictureBox5.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.PngItem_194483
        PictureBox2.Location = New Point(27, 343)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(49, 31)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 5
        PictureBox2.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe Print", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.InactiveBorder
        Label1.Location = New Point(37, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(239, 42)
        Label1.TabIndex = 1
        Label1.Text = "April's Book Store"
        ' 
        ' btnTransactions
        ' 
        btnTransactions.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTransactions.ForeColor = SystemColors.ControlLightLight
        btnTransactions.Location = New Point(12, 444)
        btnTransactions.Name = "btnTransactions"
        btnTransactions.Size = New Size(271, 49)
        btnTransactions.TabIndex = 4
        btnTransactions.Text = "Transactions"
        ' 
        ' btnCustomers
        ' 
        btnCustomers.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCustomers.ForeColor = SystemColors.ControlLightLight
        btnCustomers.Location = New Point(12, 389)
        btnCustomers.Name = "btnCustomers"
        btnCustomers.Size = New Size(271, 49)
        btnCustomers.TabIndex = 3
        btnCustomers.Text = "Customers"
        ' 
        ' btnBooks
        ' 
        btnBooks.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBooks.ForeColor = SystemColors.ControlLightLight
        btnBooks.Location = New Point(12, 334)
        btnBooks.Name = "btnBooks"
        btnBooks.Size = New Size(271, 49)
        btnBooks.TabIndex = 2
        btnBooks.Text = "Books"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Lovepik_com_400272981_book_coloring_icons
        PictureBox1.Location = New Point(37, 93)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(233, 139)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' txtAddress
        ' 
        txtAddress.Location = New Point(327, 281)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(893, 31)
        txtAddress.TabIndex = 22
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(0))
        Panel1.Controls.Add(PictureBox4)
        Panel1.Controls.Add(PictureBox5)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(btnTransactions)
        Panel1.Controls.Add(btnCustomers)
        Panel1.Controls.Add(btnBooks)
        Panel1.Controls.Add(PictureBox1)
        Panel1.ForeColor = SystemColors.InactiveCaption
        Panel1.Location = New Point(11, -15)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(300, 693)
        Panel1.TabIndex = 20
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(327, 65)
        Label5.Name = "Label5"
        Label5.Size = New Size(68, 27)
        Label5.TabIndex = 37
        Label5.Text = "Name"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(327, 156)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 27)
        Label3.TabIndex = 38
        Label3.Text = "Contact"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(327, 251)
        Label4.Name = "Label4"
        Label4.Size = New Size(88, 27)
        Label4.TabIndex = 39
        Label4.Text = "Address"
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(1081, 328)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(139, 60)
        btnRefresh.TabIndex = 45
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(454, 401)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(766, 31)
        txtSearch.TabIndex = 44
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(329, 400)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(111, 32)
        btnSearch.TabIndex = 43
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(831, 328)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(139, 60)
        btnDelete.TabIndex = 42
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(575, 328)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(139, 60)
        btnUpdate.TabIndex = 41
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(329, 328)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(139, 60)
        btnAdd.TabIndex = 40
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkOliveGreen
        ClientSize = New Size(1232, 663)
        Controls.Add(btnRefresh)
        Controls.Add(txtSearch)
        Controls.Add(btnSearch)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label5)
        Controls.Add(Label8)
        Controls.Add(DataGridView1)
        Controls.Add(txtContact)
        Controls.Add(Label2)
        Controls.Add(txtName)
        Controls.Add(txtAddress)
        Controls.Add(Panel1)
        MaximizeBox = False
        Name = "Form2"
        Text = "Form2"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents lbladd As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTransactions As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnBooks As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents btnRefresh As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
End Class
