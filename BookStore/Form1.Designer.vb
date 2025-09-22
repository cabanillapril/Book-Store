<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        btnTransactions = New Button()
        btnCustomers = New Button()
        btnBooks = New Button()
        PictureBox1 = New PictureBox()
        txtTitle = New TextBox()
        txtISBN = New TextBox()
        txtPrice = New TextBox()
        txtStock = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        isbn = New Label()
        label12 = New Label()
        txtAuthor = New TextBox()
        lbl12 = New Label()
        btnAdd = New Button()
        btnUpdate = New Button()
        btnDelete = New Button()
        btnSearch = New Button()
        DataGridView1 = New DataGridView()
        Label8 = New Label()
        Label4 = New Label()
        txtSearch = New TextBox()
        btnRefresh = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(300, 693)
        Panel1.TabIndex = 0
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
        ' txtTitle
        ' 
        txtTitle.Location = New Point(316, 112)
        txtTitle.Name = "txtTitle"
        txtTitle.Size = New Size(484, 31)
        txtTitle.TabIndex = 2
        ' 
        ' txtISBN
        ' 
        txtISBN.Location = New Point(316, 296)
        txtISBN.Name = "txtISBN"
        txtISBN.Size = New Size(484, 31)
        txtISBN.TabIndex = 3
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(858, 114)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(150, 31)
        txtPrice.TabIndex = 4
        ' 
        ' txtStock
        ' 
        txtStock.Location = New Point(1039, 114)
        txtStock.Name = "txtStock"
        txtStock.Size = New Size(150, 31)
        txtStock.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(316, 84)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 23)
        Label2.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(316, 171)
        Label3.Name = "Label3"
        Label3.Size = New Size(79, 27)
        Label3.TabIndex = 7
        Label3.Text = "Author"
        ' 
        ' isbn
        ' 
        isbn.AutoSize = True
        isbn.Font = New Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        isbn.Location = New Point(316, 264)
        isbn.Name = "isbn"
        isbn.Size = New Size(61, 29)
        isbn.TabIndex = 8
        isbn.Text = "ISBN"
        ' 
        ' label12
        ' 
        label12.AutoSize = True
        label12.Font = New Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        label12.Location = New Point(858, 78)
        label12.Name = "label12"
        label12.Size = New Size(66, 29)
        label12.TabIndex = 10
        label12.Text = "Price"
        ' 
        ' txtAuthor
        ' 
        txtAuthor.Location = New Point(316, 201)
        txtAuthor.Name = "txtAuthor"
        txtAuthor.Size = New Size(484, 31)
        txtAuthor.TabIndex = 11
        ' 
        ' lbl12
        ' 
        lbl12.AutoSize = True
        lbl12.Font = New Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbl12.Location = New Point(1039, 78)
        lbl12.Name = "lbl12"
        lbl12.Size = New Size(72, 29)
        lbl12.TabIndex = 13
        lbl12.Text = "Stock"
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(316, 343)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(139, 60)
        btnAdd.TabIndex = 14
        btnAdd.Text = "Add"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(562, 343)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(139, 60)
        btnUpdate.TabIndex = 15
        btnUpdate.Text = "Update"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(818, 343)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(139, 60)
        btnDelete.TabIndex = 16
        btnDelete.Text = "Delete"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(316, 415)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(111, 32)
        btnSearch.TabIndex = 17
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(316, 453)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(891, 204)
        DataGridView1.TabIndex = 18
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Trebuchet MS", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.Desktop
        Label8.Location = New Point(649, 22)
        Label8.Name = "Label8"
        Label8.Size = New Size(123, 49)
        Label8.TabIndex = 19
        Label8.Text = "Books"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(316, 80)
        Label4.Name = "Label4"
        Label4.Size = New Size(57, 27)
        Label4.TabIndex = 20
        Label4.Text = "Title"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(441, 416)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(766, 31)
        txtSearch.TabIndex = 21
        ' 
        ' btnRefresh
        ' 
        btnRefresh.Location = New Point(1068, 343)
        btnRefresh.Name = "btnRefresh"
        btnRefresh.Size = New Size(139, 60)
        btnRefresh.TabIndex = 22
        btnRefresh.Text = "Refresh"
        btnRefresh.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkOliveGreen
        ClientSize = New Size(1219, 672)
        Controls.Add(btnRefresh)
        Controls.Add(txtSearch)
        Controls.Add(Label4)
        Controls.Add(Label8)
        Controls.Add(DataGridView1)
        Controls.Add(btnSearch)
        Controls.Add(btnDelete)
        Controls.Add(btnUpdate)
        Controls.Add(btnAdd)
        Controls.Add(lbl12)
        Controls.Add(txtAuthor)
        Controls.Add(label12)
        Controls.Add(isbn)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtStock)
        Controls.Add(txtPrice)
        Controls.Add(txtISBN)
        Controls.Add(txtTitle)
        Controls.Add(Panel1)
        MaximizeBox = False
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTransactions As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnBooks As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents txtTitle As TextBox
    Friend WithEvents txtISBN As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtStock As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents isbn As Label
    Friend WithEvents label12 As Label
    Friend WithEvents txtAuthor As TextBox
    Friend WithEvents lbl12 As Label
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnSearch As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label8 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnRefresh As Button

End Class
