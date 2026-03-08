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
        Me.TextLabel = New DevComponents.DotNetBar.LabelX()
        Me.MessagePictureBox = New System.Windows.Forms.PictureBox()
        Me.ComboBox1 = New DevComponents.DotNetBar.Controls.ComboBoxEx()
        Me.MsgButton1 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton2 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton3 = New DevComponents.DotNetBar.ButtonX()
        Me.MsgButton4 = New DevComponents.DotNetBar.ButtonX()
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'TextLabel
        '
        Me.TextLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextLabel.AutoSize = True
        Me.TextLabel.BackColor = System.Drawing.Color.Transparent
        '
        '
        '
        Me.TextLabel.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square
        Me.TextLabel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextLabel.Location = New System.Drawing.Point(58, 4)
        Me.TextLabel.MaximumSize = New System.Drawing.Size(800, 600)
        Me.TextLabel.MinimumSize = New System.Drawing.Size(320, 21)
        Me.TextLabel.Name = "TextLabel"
        Me.TextLabel.PaddingBottom = 3
        Me.TextLabel.PaddingLeft = 3
        Me.TextLabel.PaddingRight = 3
        Me.TextLabel.PaddingTop = 3
        Me.TextLabel.Size = New System.Drawing.Size(30, 21)
        Me.TextLabel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.TextLabel.TabIndex = 19
        Me.TextLabel.Text = "Text"
        Me.TextLabel.TextLineAlignment = System.Drawing.StringAlignment.Near
        Me.TextLabel.WordWrap = True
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
        'ComboBox1
        '
        Me.ComboBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ComboBox1.DisplayMember = "Text"
        Me.ComboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.ItemHeight = 15
        Me.ComboBox1.Location = New System.Drawing.Point(204, 47)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(215, 21)
        Me.ComboBox1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled
        Me.ComboBox1.TabIndex = 25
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
        'ShowMsgForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 122)
        Me.Controls.Add(Me.MsgButton4)
        Me.Controls.Add(Me.MsgButton3)
        Me.Controls.Add(Me.MsgButton2)
        Me.Controls.Add(Me.MsgButton1)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.TextLabel)
        Me.Controls.Add(Me.PrintLabel)
        Me.Controls.Add(Me.MessagePictureBox)
        Me.DoubleBuffered = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(400, 160)
        Me.Name = "ShowMsgForm"
        Me.ShowIcon = False
        Me.Text = "Nachricht"
        CType(Me.MessagePictureBox, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MessagePictureBox As System.Windows.Forms.PictureBox
    Private WithEvents TextLabel As DevComponents.DotNetBar.LabelX
    Friend WithEvents MsgButton1 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents MsgButton2 As DevComponents.DotNetBar.ButtonX
    Friend WithEvents MsgButton3 As DevComponents.DotNetBar.ButtonX
    Public WithEvents PrintLabel As DevComponents.DotNetBar.LabelX
    Public WithEvents ComboBox1 As DevComponents.DotNetBar.Controls.ComboBoxEx
    Friend WithEvents MsgButton4 As DevComponents.DotNetBar.ButtonX
End Class
