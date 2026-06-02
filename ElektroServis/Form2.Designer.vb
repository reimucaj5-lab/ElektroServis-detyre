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
        lblKlientet = New Label()
        txtEmri = New TextBox()
        txtMbiemri = New TextBox()
        txtNumri = New TextBox()
        ComboBox1 = New ComboBox()
        RadioButton1 = New RadioButton()
        RadioButton2 = New RadioButton()
        chkRregullt = New CheckBox()
        btnFshi = New Button()
        btnRuaj = New Button()
        Problematika = New ListBox()
        PictureBox1 = New PictureBox()
        txtProblematika = New TextBox()
        txtVendbanimi = New TextBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblKlientet
        ' 
        lblKlientet.AutoSize = True
        lblKlientet.Location = New Point(1007, 9)
        lblKlientet.Name = "lblKlientet"
        lblKlientet.Size = New Size(60, 20)
        lblKlientet.TabIndex = 0
        lblKlientet.Text = "Klientet"
        ' 
        ' txtEmri
        ' 
        txtEmri.Location = New Point(751, 65)
        txtEmri.Name = "txtEmri"
        txtEmri.Size = New Size(125, 27)
        txtEmri.TabIndex = 1
        txtEmri.Text = "Emri"
        ' 
        ' txtMbiemri
        ' 
        txtMbiemri.Location = New Point(987, 65)
        txtMbiemri.Name = "txtMbiemri"
        txtMbiemri.Size = New Size(125, 27)
        txtMbiemri.TabIndex = 2
        txtMbiemri.Text = "Mbiemri"
        ' 
        ' txtNumri
        ' 
        txtNumri.Location = New Point(1208, 65)
        txtNumri.Name = "txtNumri"
        txtNumri.Size = New Size(125, 27)
        txtNumri.TabIndex = 3
        txtNumri.Text = "Telefoni"
        ' 
        ' ComboBox1
        ' 
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"Lavatrice", "Frigorifer", "Televizore", "Furre"})
        ComboBox1.Location = New Point(751, 124)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(151, 28)
        ComboBox1.TabIndex = 4
        ComboBox1.Text = "Lloji Pajisjes"
        ' 
        ' RadioButton1
        ' 
        RadioButton1.AutoSize = True
        RadioButton1.Location = New Point(751, 204)
        RadioButton1.Name = "RadioButton1"
        RadioButton1.Size = New Size(88, 24)
        RadioButton1.TabIndex = 5
        RadioButton1.TabStop = True
        RadioButton1.Text = "Mashkull"
        RadioButton1.UseVisualStyleBackColor = True
        ' 
        ' RadioButton2
        ' 
        RadioButton2.AutoSize = True
        RadioButton2.Location = New Point(987, 204)
        RadioButton2.Name = "RadioButton2"
        RadioButton2.Size = New Size(71, 24)
        RadioButton2.TabIndex = 6
        RadioButton2.TabStop = True
        RadioButton2.Text = "Femer"
        RadioButton2.UseVisualStyleBackColor = True
        ' 
        ' chkRregullt
        ' 
        chkRregullt.AutoSize = True
        chkRregullt.Location = New Point(1188, 214)
        chkRregullt.Name = "chkRregullt"
        chkRregullt.Size = New Size(129, 24)
        chkRregullt.TabIndex = 7
        chkRregullt.Text = "Klient i rregullt"
        chkRregullt.UseVisualStyleBackColor = True
        ' 
        ' btnFshi
        ' 
        btnFshi.Location = New Point(1090, 287)
        btnFshi.Name = "btnFshi"
        btnFshi.Size = New Size(94, 29)
        btnFshi.TabIndex = 8
        btnFshi.Text = "Fshi"
        btnFshi.UseVisualStyleBackColor = True
        ' 
        ' btnRuaj
        ' 
        btnRuaj.Location = New Point(823, 287)
        btnRuaj.Name = "btnRuaj"
        btnRuaj.Size = New Size(94, 29)
        btnRuaj.TabIndex = 9
        btnRuaj.Text = "Ruaj"
        btnRuaj.UseVisualStyleBackColor = True
        ' 
        ' Problematika
        ' 
        Problematika.FormattingEnabled = True
        Problematika.Location = New Point(719, 365)
        Problematika.Name = "Problematika"
        Problematika.Size = New Size(666, 384)
        Problematika.TabIndex = 10
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.images
        PictureBox1.Location = New Point(0, -1)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(716, 762)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 11
        PictureBox1.TabStop = False
        ' 
        ' txtProblematika
        ' 
        txtProblematika.Location = New Point(987, 125)
        txtProblematika.Name = "txtProblematika"
        txtProblematika.Size = New Size(125, 27)
        txtProblematika.TabIndex = 12
        txtProblematika.Text = "Problematika"
        ' 
        ' txtVendbanimi
        ' 
        txtVendbanimi.Location = New Point(1208, 125)
        txtVendbanimi.Name = "txtVendbanimi"
        txtVendbanimi.Size = New Size(125, 27)
        txtVendbanimi.TabIndex = 13
        txtVendbanimi.Text = "Vendbanimi"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1397, 773)
        Controls.Add(txtVendbanimi)
        Controls.Add(txtProblematika)
        Controls.Add(PictureBox1)
        Controls.Add(Problematika)
        Controls.Add(btnRuaj)
        Controls.Add(btnFshi)
        Controls.Add(chkRregullt)
        Controls.Add(RadioButton2)
        Controls.Add(RadioButton1)
        Controls.Add(ComboBox1)
        Controls.Add(txtNumri)
        Controls.Add(txtMbiemri)
        Controls.Add(txtEmri)
        Controls.Add(lblKlientet)
        Name = "Form2"
        Text = "Form2"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblKlientet As Label
    Friend WithEvents txtEmri As TextBox
    Friend WithEvents txtMbiemri As TextBox
    Friend WithEvents txtNumri As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents RadioButton1 As RadioButton
    Friend WithEvents RadioButton2 As RadioButton
    Friend WithEvents chkRregullt As CheckBox
    Friend WithEvents btnFshi As Button
    Friend WithEvents btnRuaj As Button
    Friend WithEvents Problematika As ListBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtProblematika As TextBox
    Friend WithEvents txtVendbanimi As TextBox
End Class
