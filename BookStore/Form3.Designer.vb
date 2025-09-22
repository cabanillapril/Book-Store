<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        txtAddress = New Label()
        Label3 = New Label()
        Label2 = New Label()
        txtCustomerID = New TextBox()
        Panel1 = New Panel()
        PictureBox4 = New PictureBox()
        PictureBox5 = New PictureBox()
        PictureBox2 = New PictureBox()
        Label1 = New Label()
        btnTransactions = New Button()
        btnCustomers = New Button()
        btnBooks = New Button()
        PictureBox1 = New PictureBox()
        BtnRecordTransaction = New Button()
        Label5 = New Label()
        DataGridView1 = New DataGridView()
        txtBookID = New TextBox()
        btnViewHistory = New Button()
        Label4 = New Label()
        txtSearch = New TextBox()
        btnSearch = New Button()
        txtQuantity = New TextBox()
        txtPrice = New TextBox()
        btnDel = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Trebuchet MS", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.Desktop
        Label8.Location = New Point(619, 9)
        Label8.Name = "Label8"
        Label8.Size = New Size(243, 49)
        Label8.TabIndex = 50
        Label8.Text = "Transactions"
        ' 
        ' txtAddress
        ' 
        txtAddress.AutoSize = True
        txtAddress.Font = New Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtAddress.Location = New Point(326, 241)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(107, 29)
        txtAddress.TabIndex = 42
        txtAddress.Text = "Quantity"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(326, 148)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 27)
        Label3.TabIndex = 41
        Label3.Text = "Book ID"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Trebuchet MS", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(326, 68)
        Label2.Name = "Label2"
        Label2.Size = New Size(0, 23)
        Label2.TabIndex = 40
        ' 
        ' txtCustomerID
        ' 
        txtCustomerID.Location = New Point(326, 89)
        txtCustomerID.Name = "txtCustomerID"
        txtCustomerID.Size = New Size(867, 31)
        txtCustomerID.TabIndex = 38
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
        Panel1.Location = New Point(-1, -16)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(311, 693)
        Panel1.TabIndex = 37
        ' 
        ' PictureBox4
        ' 
        PictureBox4.Image = My.Resources.Resources.PngItem_2434197
        PictureBox4.Location = New Point(23, 418)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(49, 31)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 8
        PictureBox4.TabStop = False
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources.PngItem_6505116
        PictureBox5.Location = New Point(23, 473)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(49, 31)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 7
        PictureBox5.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.PngItem_194483
        PictureBox2.Location = New Point(23, 363)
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
        Label1.Location = New Point(33, 51)
        Label1.Name = "Label1"
        Label1.Size = New Size(239, 42)
        Label1.TabIndex = 1
        Label1.Text = "April's Book Store"
        ' 
        ' btnTransactions
        ' 
        btnTransactions.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnTransactions.ForeColor = SystemColors.ControlLightLight
        btnTransactions.Location = New Point(8, 464)
        btnTransactions.Name = "btnTransactions"
        btnTransactions.Size = New Size(271, 49)
        btnTransactions.TabIndex = 4
        btnTransactions.Text = "Transactions"
        ' 
        ' btnCustomers
        ' 
        btnCustomers.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCustomers.ForeColor = SystemColors.ControlLightLight
        btnCustomers.Location = New Point(8, 409)
        btnCustomers.Name = "btnCustomers"
        btnCustomers.Size = New Size(271, 49)
        btnCustomers.TabIndex = 3
        btnCustomers.Text = "Customers"
        ' 
        ' btnBooks
        ' 
        btnBooks.Font = New Font("Trebuchet MS", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnBooks.ForeColor = SystemColors.ControlLightLight
        btnBooks.Location = New Point(8, 354)
        btnBooks.Name = "btnBooks"
        btnBooks.Size = New Size(271, 49)
        btnBooks.TabIndex = 2
        btnBooks.Text = "Books"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Lovepik_com_400272981_book_coloring_icons
        PictureBox1.Location = New Point(33, 113)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(233, 139)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 1
        PictureBox1.TabStop = False
        ' 
        ' BtnRecordTransaction
        ' 
        BtnRecordTransaction.Location = New Point(326, 318)
        BtnRecordTransaction.Name = "BtnRecordTransaction"
        BtnRecordTransaction.Size = New Size(197, 60)
        BtnRecordTransaction.TabIndex = 45
        BtnRecordTransaction.Text = "Record Transaction"
        BtnRecordTransaction.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Trebuchet MS", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(326, 59)
        Label5.Name = "Label5"
        Label5.Size = New Size(133, 27)
        Label5.TabIndex = 44
        Label5.Text = "Customer ID"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(326, 430)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 62
        DataGridView1.Size = New Size(867, 204)
        DataGridView1.TabIndex = 49
        ' 
        ' txtBookID
        ' 
        txtBookID.Location = New Point(326, 178)
        txtBookID.Name = "txtBookID"
        txtBookID.Size = New Size(867, 31)
        txtBookID.TabIndex = 43
        ' 
        ' btnViewHistory
        ' 
        btnViewHistory.Location = New Point(665, 318)
        btnViewHistory.Name = "btnViewHistory"
        btnViewHistory.Size = New Size(197, 60)
        btnViewHistory.TabIndex = 51
        btnViewHistory.Text = "View History"
        btnViewHistory.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Trebuchet MS", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(960, 241)
        Label4.Name = "Label4"
        Label4.Size = New Size(66, 29)
        Label4.TabIndex = 54
        Label4.Text = "Price"
        ' 
        ' txtSearch
        ' 
        txtSearch.Location = New Point(448, 393)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(745, 31)
        txtSearch.TabIndex = 56
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(326, 392)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(108, 32)
        btnSearch.TabIndex = 55
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' txtQuantity
        ' 
        txtQuantity.Location = New Point(326, 273)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(233, 31)
        txtQuantity.TabIndex = 39
        ' 
        ' txtPrice
        ' 
        txtPrice.Location = New Point(960, 273)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(233, 31)
        txtPrice.TabIndex = 53
        ' 
        ' btnDel
        ' 
        btnDel.Location = New Point(1001, 318)
        btnDel.Name = "btnDel"
        btnDel.Size = New Size(192, 60)
        btnDel.TabIndex = 57
        btnDel.Text = "Delete"
        btnDel.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.DarkOliveGreen
        ClientSize = New Size(1226, 661)
        Controls.Add(btnDel)
        Controls.Add(txtSearch)
        Controls.Add(btnSearch)
        Controls.Add(Label4)
        Controls.Add(txtPrice)
        Controls.Add(btnViewHistory)
        Controls.Add(Label8)
        Controls.Add(txtAddress)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtCustomerID)
        Controls.Add(txtQuantity)
        Controls.Add(Panel1)
        Controls.Add(BtnRecordTransaction)
        Controls.Add(Label5)
        Controls.Add(DataGridView1)
        Controls.Add(txtBookID)
        MaximizeBox = False
        Name = "Form3"
        Text = "Form3"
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

    Friend WithEvents Label8 As Label
    Friend WithEvents txtAddress As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerID As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTransactions As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnBooks As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BtnRecordTransaction As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtBookID As TextBox
    Friend WithEvents btnViewHistory As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents btnDel As Button

End Class
