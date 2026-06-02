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
        DataGridView1 = New DataGridView()
        btnStatistika = New Button()
        lblEcuria = New Label()
        lblFrigorifer = New Label()
        lblLavatrice = New Label()
        lblTotali = New Label()
        lblTelevizor = New Label()
        lblFurra = New Label()
        PictureBox1 = New PictureBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(648, 63)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(417, 449)
        DataGridView1.TabIndex = 0
        ' 
        ' btnStatistika
        ' 
        btnStatistika.Location = New Point(1190, 34)
        btnStatistika.Name = "btnStatistika"
        btnStatistika.Size = New Size(94, 29)
        btnStatistika.TabIndex = 1
        btnStatistika.Text = "Statistika"
        btnStatistika.UseVisualStyleBackColor = True
        ' 
        ' lblEcuria
        ' 
        lblEcuria.AutoSize = True
        lblEcuria.Location = New Point(952, 9)
        lblEcuria.Name = "lblEcuria"
        lblEcuria.Size = New Size(104, 20)
        lblEcuria.TabIndex = 2
        lblEcuria.Text = "Ecuria e punes"
        ' 
        ' lblFrigorifer
        ' 
        lblFrigorifer.AutoSize = True
        lblFrigorifer.Location = New Point(1190, 197)
        lblFrigorifer.Name = "lblFrigorifer"
        lblFrigorifer.Size = New Size(70, 20)
        lblFrigorifer.TabIndex = 3
        lblFrigorifer.Text = "Frigorifer"
        ' 
        ' lblLavatrice
        ' 
        lblLavatrice.AutoSize = True
        lblLavatrice.Location = New Point(1190, 143)
        lblLavatrice.Name = "lblLavatrice"
        lblLavatrice.Size = New Size(68, 20)
        lblLavatrice.TabIndex = 4
        lblLavatrice.Text = "Lavatrice"
        ' 
        ' lblTotali
        ' 
        lblTotali.AutoSize = True
        lblTotali.Location = New Point(1196, 339)
        lblTotali.Name = "lblTotali"
        lblTotali.Size = New Size(46, 20)
        lblTotali.TabIndex = 5
        lblTotali.Text = "Totali"
        ' 
        ' lblTelevizor
        ' 
        lblTelevizor.AutoSize = True
        lblTelevizor.Location = New Point(1190, 87)
        lblTelevizor.Name = "lblTelevizor"
        lblTelevizor.Size = New Size(68, 20)
        lblTelevizor.TabIndex = 6
        lblTelevizor.Text = "Televizor"
        ' 
        ' lblFurra
        ' 
        lblFurra.AutoSize = True
        lblFurra.Location = New Point(1200, 254)
        lblFurra.Name = "lblFurra"
        lblFurra.Size = New Size(42, 20)
        lblFurra.TabIndex = 7
        lblFurra.Text = "Furra"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.Statistica_2026_1024x683
        PictureBox1.Location = New Point(0, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(642, 763)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 8
        PictureBox1.TabStop = False
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1368, 764)
        Controls.Add(PictureBox1)
        Controls.Add(lblFurra)
        Controls.Add(lblTelevizor)
        Controls.Add(lblTotali)
        Controls.Add(lblLavatrice)
        Controls.Add(lblFrigorifer)
        Controls.Add(lblEcuria)
        Controls.Add(btnStatistika)
        Controls.Add(DataGridView1)
        Name = "Form3"
        Text = "Form3"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnStatistika As Button
    Friend WithEvents lblEcuria As Label
    Friend WithEvents lblFrigorifer As Label
    Friend WithEvents lblLavatrice As Label
    Friend WithEvents lblTotali As Label
    Friend WithEvents lblTelevizor As Label
    Friend WithEvents lblFurra As Label
    Friend WithEvents PictureBox1 As PictureBox
End Class
