<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMessage
    Inherits DevComponents.DotNetBar.OfficeForm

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
        Me.PrintLabel = New DevComponents.DotNetBar.LabelX()
        Me.MessagePictureBox = New System.Windows.Forms.PictureBox()
        Me.MsgButton1 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton2 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton3 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton4 = New DevComponents.DotNetBar.ButtonX()
        Me.TextLabel = New Krypton.Toolkit.KryptonLabel()
        Me.ComboBox1 = New Krypton.Toolkit.KryptonComboBox()
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ComboBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PrintLabel
        '
        Me.PrintLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PrintLabel.AutoSize = True
        Me.PrintLabel.BackColor = System.Drawing.Color.Gainsboro
        '
        '
        '
        Me.PrintLabel.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.PrintLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PrintLabel.ForeColor = System.Drawing.Color.Blue
        Me.PrintLabel.Location = New System.Drawing.Point(326, 74)
        Me.PrintLabel.Name = "PrintLabel"
        Me.PrintLabel.Size = New System.Drawing.Size(93, 15)
        Me.PrintLabel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.PrintLabel.TabIndex = 24
        Me.PrintLabel.Text = "Print this message"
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
        'MsgButton1
        '
        Me.MsgButton1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.MsgButton1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MsgButton1.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.MsgButton1.Location = New System.Drawing.Point(325, 93)
        Me.MsgButton1.Name = "MsgButton1"
        Me.MsgButton1.Size = New System.Drawing.Size(94, 23)
        Me.MsgButton1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.MsgButton1.TabIndex = 26
        Me.MsgButton1.Text = "Button 1"
        '
        'MsgButton2
        '
        Me.MsgButton2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.MsgButton2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MsgButton2.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.MsgButton2.Location = New System.Drawing.Point(225, 93)
        Me.MsgButton2.Name = "MsgButton2"
        Me.MsgButton2.Size = New System.Drawing.Size(94, 23)
        Me.MsgButton2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.MsgButton2.TabIndex = 27
        Me.MsgButton2.Text = "Button 2"
        '
        'MsgButton3
        '
        Me.MsgButton3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.MsgButton3.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MsgButton3.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.MsgButton3.Location = New System.Drawing.Point(125, 93)
        Me.MsgButton3.Name = "MsgButton3"
        Me.MsgButton3.Size = New System.Drawing.Size(94, 23)
        Me.MsgButton3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.MsgButton3.TabIndex = 28
        Me.MsgButton3.Text = "Button 3"
        '
        'MsgButton4
        '
        Me.MsgButton4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton
        Me.MsgButton4.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MsgButton4.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground
        Me.MsgButton4.Location = New System.Drawing.Point(25, 93)
        Me.MsgButton4.Name = "MsgButton4"
        Me.MsgButton4.Size = New System.Drawing.Size(94, 23)
        Me.MsgButton4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.MsgButton4.TabIndex = 29
        Me.MsgButton4.Text = "Button 4"
        '
        'TextLabel
        '
        Me.TextLabel.Location = New System.Drawing.Point(59, 5)
        Me.TextLabel.Name = "TextLabel"
        Me.TextLabel.Size = New System.Drawing.Size(33, 21)
        Me.TextLabel.TabIndex = 0
        Me.TextLabel.Values.Text = "Text"
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownWidth = 215
        Me.ComboBox1.Location = New System.Drawing.Point(204, 46)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(215, 22)
        Me.ComboBox1.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near
        Me.ComboBox1.TabIndex = 30
        Me.ComboBox1.Text = "KryptonComboBox1"
        '
        'frmMessage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 122)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.TextLabel)
        Me.Controls.Add(Me.MsgButton4)
        Me.Controls.Add(Me.MsgButton3)
        Me.Controls.Add(Me.MsgButton2)
        Me.Controls.Add(Me.MsgButton1)
        Me.Controls.Add(Me.PrintLabel)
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
    Friend WithEvents MsgButton1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents MsgButton2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents MsgButton3 As DevComponents.DotNetBar.ButtonX
    Public WithEvents PrintLabel As DevComponents.DotNetBar.LabelX
    Friend WithEvents MsgButton4 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents TextLabel As Krypton.Toolkit.KryptonLabel
    Friend WithEvents ComboBox1 As Krypton.Toolkit.KryptonComboBox
End Class
