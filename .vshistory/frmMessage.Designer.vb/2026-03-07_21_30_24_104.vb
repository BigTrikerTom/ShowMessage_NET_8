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
        Me.TextLabel1 = New Krypton.Toolkit.KryptonLabel()
        Me.ComboBox1 = New Krypton.Toolkit.KryptonComboBox()
        Me.msgButton1 = New Krypton.Toolkit.KryptonButton()
        Me.msgButton2 = New Krypton.Toolkit.KryptonButton()
        Me.msgButton3 = New Krypton.Toolkit.KryptonButton()
        Me.msgButton4 = New Krypton.Toolkit.KryptonButton()
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ComboBox1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'TextLabel1
        '
        Me.TextLabel1.Location = New System.Drawing.Point(59, 5)
        Me.TextLabel1.Name = "TextLabel1"
        Me.TextLabel1.Size = New System.Drawing.Size(33, 21)
        Me.TextLabel1.TabIndex = 0
        Me.TextLabel1.Values.Text = "Text"
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownWidth = 215
        Me.ComboBox1.Location = New System.Drawing.Point(204, 65)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(215, 22)
        Me.ComboBox1.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        Me.ComboBox1.TabIndex = 30
        Me.ComboBox1.Text = "KryptonComboBox1"
        '
        'msgButton1
        '
        Me.msgButton1.Location = New System.Drawing.Point(325, 93)
        Me.msgButton1.Name = "msgButton1"
        Me.msgButton1.Size = New System.Drawing.Size(94, 23)
        Me.msgButton1.TabIndex = 31
        Me.msgButton1.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.msgButton1.Values.Text = "Button1"
        '
        'msgButton2
        '
        Me.msgButton2.Location = New System.Drawing.Point(225, 93)
        Me.msgButton2.Name = "msgButton2"
        Me.msgButton2.Size = New System.Drawing.Size(94, 23)
        Me.msgButton2.TabIndex = 32
        Me.msgButton2.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.msgButton2.Values.Text = "Button2"
        '
        'msgButton3
        '
        Me.msgButton3.Location = New System.Drawing.Point(125, 93)
        Me.msgButton3.Name = "msgButton3"
        Me.msgButton3.Size = New System.Drawing.Size(94, 23)
        Me.msgButton3.TabIndex = 33
        Me.msgButton3.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.msgButton3.Values.Text = "Button3"
        '
        'msgButton4
        '
        Me.msgButton4.Location = New System.Drawing.Point(25, 93)
        Me.msgButton4.Name = "msgButton4"
        Me.msgButton4.Size = New System.Drawing.Size(94, 23)
        Me.msgButton4.TabIndex = 34
        Me.msgButton4.Values.DropDownArrowColor = System.Drawing.Color.Empty
        Me.msgButton4.Values.Text = "Button4"
        '
        'frmMessage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 122)
        Me.Controls.Add(Me.msgButton4)
        Me.Controls.Add(Me.msgButton3)
        Me.Controls.Add(Me.msgButton2)
        Me.Controls.Add(Me.msgButton1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.TextLabel1)
        Me.Controls.Add(Me.MessagePictureBox)
        Me.DoubleBuffered = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(400, 160)
        Me.Name = "frmMessage"
        Me.ShowIcon = False
        Me.Text = "Nachricht"
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ComboBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MessagePictureBox As System.Windows.Forms.PictureBox
    Friend WithEvents TextLabel1 As Krypton.Toolkit.KryptonLabel
    Friend WithEvents ComboBox1 As Krypton.Toolkit.KryptonComboBox
    Friend WithEvents msgButton1 As Krypton.Toolkit.KryptonButton
    Friend WithEvents msgButton2 As Krypton.Toolkit.KryptonButton
    Friend WithEvents msgButton3 As Krypton.Toolkit.KryptonButton
    Friend WithEvents msgButton4 As Krypton.Toolkit.KryptonButton
End Class
