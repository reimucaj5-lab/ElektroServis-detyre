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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Label1 = New Label()
        btnKlientet = New Button()
        btnPajijset = New Button()
        btnRaportet = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(639, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(174, 20)
        Label1.TabIndex = 0
        Label1.Text = "Servis Elektroshtepiakesh"
        ' 
        ' btnKlientet
        ' 
        btnKlientet.BackColor = SystemColors.InactiveCaptionText
        btnKlientet.ForeColor = SystemColors.Highlight
        btnKlientet.Location = New Point(411, 121)
        btnKlientet.Name = "btnKlientet"
        btnKlientet.Size = New Size(191, 72)
        btnKlientet.TabIndex = 1
        btnKlientet.Text = "Klientet"
        btnKlientet.UseVisualStyleBackColor = False
        ' 
        ' btnPajijset
        ' 
        btnPajijset.BackColor = SystemColors.ActiveCaptionText
        btnPajijset.ForeColor = SystemColors.Highlight
        btnPajijset.Location = New Point(682, 121)
        btnPajijset.Name = "btnPajijset"
        btnPajijset.Size = New Size(197, 72)
        btnPajijset.TabIndex = 2
        btnPajijset.Text = "Paisjet"
        btnPajijset.UseVisualStyleBackColor = False
        ' 
        ' btnRaportet
        ' 
        btnRaportet.BackColor = SystemColors.ActiveCaptionText
        btnRaportet.ForeColor = SystemColors.HotTrack
        btnRaportet.Location = New Point(976, 121)
        btnRaportet.Name = "btnRaportet"
        btnRaportet.Size = New Size(186, 72)
        btnRaportet.TabIndex = 3
        btnRaportet.Text = "Raportet"
        btnRaportet.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(1, -15)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(1399, 768)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1372, 750)
        Controls.Add(btnRaportet)
        Controls.Add(btnPajijset)
        Controls.Add(btnKlientet)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnKlientet As Button
    Friend WithEvents btnPajijset As Button
    Friend WithEvents btnRaportet As Button
    Friend WithEvents PictureBox1 As PictureBox

End Class
