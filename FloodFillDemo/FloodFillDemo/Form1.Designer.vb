<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.cmbImages = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.pboxMain = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.ColorSelector1 = New FloodFillDemo.ColorSelector()
        CType(Me.pboxMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cmbImages
        '
        Me.cmbImages.FormattingEnabled = True
        Me.cmbImages.Location = New System.Drawing.Point(13, 29)
        Me.cmbImages.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbImages.Name = "cmbImages"
        Me.cmbImages.Size = New System.Drawing.Size(221, 24)
        Me.cmbImages.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Select Image"
        '
        'pboxMain
        '
        Me.pboxMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pboxMain.Location = New System.Drawing.Point(244, 76)
        Me.pboxMain.Name = "pboxMain"
        Me.pboxMain.Size = New System.Drawing.Size(300, 300)
        Me.pboxMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pboxMain.TabIndex = 2
        Me.pboxMain.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(241, 57)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(291, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "Click anywhere on the image to fill from that point"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(12, 57)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Select Color"
        '
        'ColorSelector1
        '
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.Maroon)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.Gray)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer)))
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.ForestGreen)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.DeepSkyBlue)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.Goldenrod)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.Gold)
        Me.ColorSelector1.Colors.Add(System.Drawing.Color.Olive)
        Me.ColorSelector1.Location = New System.Drawing.Point(13, 76)
        Me.ColorSelector1.Name = "ColorSelector1"
        Me.ColorSelector1.Size = New System.Drawing.Size(221, 182)
        Me.ColorSelector1.TabIndex = 4
        Me.ColorSelector1.Text = "ColorSelector1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(568, 393)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ColorSelector1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.pboxMain)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbImages)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.pboxMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents cmbImages As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents pboxMain As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ColorSelector1 As ColorSelector
    Friend WithEvents Label3 As Label
End Class
