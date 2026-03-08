<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMessage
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
        Me.MessagePictureBox = New System.Windows.Forms.PictureBox()
        Me.msgButton1 = New System.Windows.Forms.Button()
        Me.msgButton2 = New System.Windows.Forms.Button()
        Me.msgButton3 = New System.Windows.Forms.Button()
        Me.msgButton4 = New System.Windows.Forms.Button()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.TextLabel1 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PrintLabel = New System.Windows.Forms.Label()
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MessagePictureBox
        '
        Me.MessagePictureBox.BackColor = System.Drawing.Color.Transparent
        Me.MessagePictureBox.Location = New System.Drawing.Point(4, 4)
        Me.MessagePictureBox.Name = "MessagePictureBox"
        Me.MessagePictureBox.Size = New System.Drawing.Size(48, 48)
        Me.MessagePictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.MessagePictureBox.TabIndex = 18
        Me.MessagePictureBox.TabStop = False
        '
        'msgButton1
        '
        Me.msgButton1.Location = New System.Drawing.Point(325, 93)
        Me.msgButton1.Name = "msgButton1"
        Me.msgButton1.Size = New System.Drawing.Size(94, 23)
        Me.msgButton1.TabIndex = 35
        Me.msgButton1.Text = "Button1"
        Me.msgButton1.UseVisualStyleBackColor = True
        '
        'msgButton2
        '
        Me.msgButton2.Location = New System.Drawing.Point(225, 93)
        Me.msgButton2.Name = "msgButton2"
        Me.msgButton2.Size = New System.Drawing.Size(94, 23)
        Me.msgButton2.TabIndex = 36
        Me.msgButton2.Text = "Button2"
        Me.msgButton2.UseVisualStyleBackColor = True
        '
        'msgButton3
        '
        Me.msgButton3.Location = New System.Drawing.Point(125, 93)
        Me.msgButton3.Name = "msgButton3"
        Me.msgButton3.Size = New System.Drawing.Size(94, 23)
        Me.msgButton3.TabIndex = 37
        Me.msgButton3.Text = "Button3"
        Me.msgButton3.UseVisualStyleBackColor = True
        '
        'msgButton4
        '
        Me.msgButton4.Location = New System.Drawing.Point(25, 93)
        Me.msgButton4.Name = "msgButton4"
        Me.msgButton4.Size = New System.Drawing.Size(94, 23)
        Me.msgButton4.TabIndex = 38
        Me.msgButton4.Text = "Button4"
        Me.msgButton4.UseVisualStyleBackColor = True
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(225, 66)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(194, 21)
        Me.ComboBox1.TabIndex = 39
        '
        'TextLabel1
        '
        Me.TextLabel1.Location = New System.Drawing.Point(58, 4)
        Me.TextLabel1.Name = "TextLabel1"
        Me.TextLabel1.Size = New System.Drawing.Size(361, 59)
        Me.TextLabel1.TabIndex = 40
        Me.TextLabel1.Text = "Label1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 41
        Me.Label1.Text = "Label1"
        '
        'PrintLabel
        '
        Me.PrintLabel.AutoSize = True
        Me.PrintLabel.Location = New System.Drawing.Point(22, 74)
        Me.PrintLabel.Name = "PrintLabel"
        Me.PrintLabel.Size = New System.Drawing.Size(39, 13)
        Me.PrintLabel.TabIndex = 42
        Me.PrintLabel.Text = "Label2"
        '
        'frmMessage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 122)
        Me.Controls.Add(Me.PrintLabel)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextLabel1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.msgButton4)
        Me.Controls.Add(Me.msgButton3)
        Me.Controls.Add(Me.msgButton2)
        Me.Controls.Add(Me.msgButton1)
        Me.Controls.Add(Me.MessagePictureBox)
        Me.DoubleBuffered = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(400, 160)
        Me.Name = "frmMessage"
        Me.ShowIcon = False
        Me.Text = "Nachricht"
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MessagePictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents msgButton1 As Button
    Friend WithEvents msgButton2 As Button
    Friend WithEvents msgButton3 As Button
    Friend WithEvents msgButton4 As Button
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextLabel1 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PrintLabel As Label
End Class
