<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTest
    'Inherits System.Windows.Forms.Form
    Inherits DevComponents.DotNetBar.OfficeForm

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
        Me.components = New System.ComponentModel.Container()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.LoremIpsumButton = New System.Windows.Forms.Button()
        Me.DeprecatedButton = New System.Windows.Forms.Button()
        Me.FeatureUnavailableButton = New System.Windows.Forms.Button()
        Me.AccessDeniedButton = New System.Windows.Forms.Button()
        Me.GeneralErrorButton = New System.Windows.Forms.Button()
        Me.FileErrorButton = New System.Windows.Forms.Button()
        Me.COMErrorButton = New System.Windows.Forms.Button()
        Me.DatabaseErrorButton = New System.Windows.Forms.Button()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.HelloWorldTitleButton = New System.Windows.Forms.Button()
        Me.HelloWorldIconButton = New System.Windows.Forms.Button()
        Me.HelloWorldTextButton = New System.Windows.Forms.Button()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.CleanBathtubButton = New System.Windows.Forms.Button()
        Me.DoYouLikeCurryButton = New System.Windows.Forms.Button()
        Me.IfYouProceedButton = New System.Windows.Forms.Button()
        Me.StyleManager1 = New DevComponents.DotNetBar.StyleManager(Me.components)
        Me.GroupBox1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.SuspendLayout
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LoremIpsumButton)
        Me.GroupBox1.Controls.Add(Me.DeprecatedButton)
        Me.GroupBox1.Controls.Add(Me.FeatureUnavailableButton)
        Me.GroupBox1.Controls.Add(Me.AccessDeniedButton)
        Me.GroupBox1.Controls.Add(Me.GeneralErrorButton)
        Me.GroupBox1.Controls.Add(Me.FileErrorButton)
        Me.GroupBox1.Controls.Add(Me.COMErrorButton)
        Me.GroupBox1.Controls.Add(Me.DatabaseErrorButton)
        Me.GroupBox1.Location = New System.Drawing.Point(4, 112)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(370, 135)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "ShowMsg - Other"
        '
        'LoremIpsumButton
        '
        Me.LoremIpsumButton.Location = New System.Drawing.Point(192, 104)
        Me.LoremIpsumButton.Name = "LoremIpsumButton"
        Me.LoremIpsumButton.Size = New System.Drawing.Size(168, 23)
        Me.LoremIpsumButton.TabIndex = 10
        Me.LoremIpsumButton.Text = "Lorem ipsum"
        Me.LoremIpsumButton.UseVisualStyleBackColor = true
        '
        'DeprecatedButton
        '
        Me.DeprecatedButton.Location = New System.Drawing.Point(192, 76)
        Me.DeprecatedButton.Name = "DeprecatedButton"
        Me.DeprecatedButton.Size = New System.Drawing.Size(168, 23)
        Me.DeprecatedButton.TabIndex = 9
        Me.DeprecatedButton.Text = "Deprecated"
        Me.DeprecatedButton.UseVisualStyleBackColor = true
        '
        'FeatureUnavailableButton
        '
        Me.FeatureUnavailableButton.Location = New System.Drawing.Point(192, 48)
        Me.FeatureUnavailableButton.Name = "FeatureUnavailableButton"
        Me.FeatureUnavailableButton.Size = New System.Drawing.Size(168, 23)
        Me.FeatureUnavailableButton.TabIndex = 8
        Me.FeatureUnavailableButton.Text = "Feature unavailable"
        Me.FeatureUnavailableButton.UseVisualStyleBackColor = true
        '
        'AccessDeniedButton
        '
        Me.AccessDeniedButton.Location = New System.Drawing.Point(192, 20)
        Me.AccessDeniedButton.Name = "AccessDeniedButton"
        Me.AccessDeniedButton.Size = New System.Drawing.Size(168, 23)
        Me.AccessDeniedButton.TabIndex = 7
        Me.AccessDeniedButton.Text = "Access denied"
        Me.AccessDeniedButton.UseVisualStyleBackColor = true
        '
        'GeneralErrorButton
        '
        Me.GeneralErrorButton.Location = New System.Drawing.Point(8, 104)
        Me.GeneralErrorButton.Name = "GeneralErrorButton"
        Me.GeneralErrorButton.Size = New System.Drawing.Size(168, 23)
        Me.GeneralErrorButton.TabIndex = 6
        Me.GeneralErrorButton.Text = "Show general error"
        Me.GeneralErrorButton.UseVisualStyleBackColor = true
        '
        'FileErrorButton
        '
        Me.FileErrorButton.Location = New System.Drawing.Point(8, 76)
        Me.FileErrorButton.Name = "FileErrorButton"
        Me.FileErrorButton.Size = New System.Drawing.Size(168, 23)
        Me.FileErrorButton.TabIndex = 5
        Me.FileErrorButton.Text = "Show file error"
        Me.FileErrorButton.UseVisualStyleBackColor = true
        '
        'COMErrorButton
        '
        Me.COMErrorButton.Location = New System.Drawing.Point(8, 48)
        Me.COMErrorButton.Name = "COMErrorButton"
        Me.COMErrorButton.Size = New System.Drawing.Size(168, 23)
        Me.COMErrorButton.TabIndex = 4
        Me.COMErrorButton.Text = "System Exception"
        Me.COMErrorButton.UseVisualStyleBackColor = true
        '
        'DatabaseErrorButton
        '
        Me.DatabaseErrorButton.Location = New System.Drawing.Point(8, 20)
        Me.DatabaseErrorButton.Name = "DatabaseErrorButton"
        Me.DatabaseErrorButton.Size = New System.Drawing.Size(168, 23)
        Me.DatabaseErrorButton.TabIndex = 3
        Me.DatabaseErrorButton.Text = "Error mit innerEx"
        Me.DatabaseErrorButton.UseVisualStyleBackColor = true
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.HelloWorldTitleButton)
        Me.GroupBox2.Controls.Add(Me.HelloWorldIconButton)
        Me.GroupBox2.Controls.Add(Me.HelloWorldTextButton)
        Me.GroupBox2.Location = New System.Drawing.Point(4, 4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(184, 108)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "ShowMsg - Info"
        '
        'HelloWorldTitleButton
        '
        Me.HelloWorldTitleButton.Location = New System.Drawing.Point(8, 76)
        Me.HelloWorldTitleButton.Name = "HelloWorldTitleButton"
        Me.HelloWorldTitleButton.Size = New System.Drawing.Size(168, 23)
        Me.HelloWorldTitleButton.TabIndex = 2
        Me.HelloWorldTitleButton.Text = "Error mit sound"
        Me.HelloWorldTitleButton.UseVisualStyleBackColor = true
        '
        'HelloWorldIconButton
        '
        Me.HelloWorldIconButton.Location = New System.Drawing.Point(8, 48)
        Me.HelloWorldIconButton.Name = "HelloWorldIconButton"
        Me.HelloWorldIconButton.Size = New System.Drawing.Size(168, 23)
        Me.HelloWorldIconButton.TabIndex = 1
        Me.HelloWorldIconButton.Text = "Dropdown"
        Me.HelloWorldIconButton.UseVisualStyleBackColor = true
        '
        'HelloWorldTextButton
        '
        Me.HelloWorldTextButton.Location = New System.Drawing.Point(8, 20)
        Me.HelloWorldTextButton.Name = "HelloWorldTextButton"
        Me.HelloWorldTextButton.Size = New System.Drawing.Size(168, 23)
        Me.HelloWorldTextButton.TabIndex = 0
        Me.HelloWorldTextButton.Text = "Langer Text"
        Me.HelloWorldTextButton.UseVisualStyleBackColor = true
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.CleanBathtubButton)
        Me.GroupBox3.Controls.Add(Me.DoYouLikeCurryButton)
        Me.GroupBox3.Controls.Add(Me.IfYouProceedButton)
        Me.GroupBox3.Location = New System.Drawing.Point(188, 4)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(186, 108)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "ShowMsg - Interactive"
        '
        'CleanBathtubButton
        '
        Me.CleanBathtubButton.Location = New System.Drawing.Point(8, 76)
        Me.CleanBathtubButton.Name = "CleanBathtubButton"
        Me.CleanBathtubButton.Size = New System.Drawing.Size(168, 23)
        Me.CleanBathtubButton.TabIndex = 5
        Me.CleanBathtubButton.Text = "4 Buttons"
        Me.CleanBathtubButton.UseVisualStyleBackColor = true
        '
        'DoYouLikeCurryButton
        '
        Me.DoYouLikeCurryButton.Location = New System.Drawing.Point(8, 48)
        Me.DoYouLikeCurryButton.Name = "DoYouLikeCurryButton"
        Me.DoYouLikeCurryButton.Size = New System.Drawing.Size(168, 23)
        Me.DoYouLikeCurryButton.TabIndex = 4
        Me.DoYouLikeCurryButton.Text = "3 Buttons"
        Me.DoYouLikeCurryButton.UseVisualStyleBackColor = true
        '
        'IfYouProceedButton
        '
        Me.IfYouProceedButton.Location = New System.Drawing.Point(8, 20)
        Me.IfYouProceedButton.Name = "IfYouProceedButton"
        Me.IfYouProceedButton.Size = New System.Drawing.Size(168, 23)
        Me.IfYouProceedButton.TabIndex = 3
        Me.IfYouProceedButton.Text = "If you proceed... "
        Me.IfYouProceedButton.UseVisualStyleBackColor = true
        '
        'StyleManager1
        '
        Me.StyleManager1.ManagerStyle = DevComponents.DotNetBar.eStyle.Office2010Blue
        Me.StyleManager1.MetroColorParameters = New DevComponents.DotNetBar.Metro.ColorTables.MetroColorGeneratorParameters(System.Drawing.Color.White, System.Drawing.Color.FromArgb(CType(CType(43,Byte),Integer), CType(CType(87,Byte),Integer), CType(CType(154,Byte),Integer)))
        '
        'frmTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(378, 248)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.DoubleBuffered = true
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmTest"
        Me.Padding = New System.Windows.Forms.Padding(4)
        Me.Text = "ShowMsg Demo"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox3.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents HelloWorldTextButton As System.Windows.Forms.Button
    Friend WithEvents HelloWorldTitleButton As System.Windows.Forms.Button
    Friend WithEvents HelloWorldIconButton As System.Windows.Forms.Button
    Friend WithEvents CleanBathtubButton As System.Windows.Forms.Button
    Friend WithEvents DoYouLikeCurryButton As System.Windows.Forms.Button
    Friend WithEvents IfYouProceedButton As System.Windows.Forms.Button
    Friend WithEvents DatabaseErrorButton As System.Windows.Forms.Button
    Friend WithEvents GeneralErrorButton As System.Windows.Forms.Button
    Friend WithEvents FileErrorButton As System.Windows.Forms.Button
    Friend WithEvents COMErrorButton As System.Windows.Forms.Button
    Friend WithEvents AccessDeniedButton As System.Windows.Forms.Button
    Friend WithEvents DeprecatedButton As System.Windows.Forms.Button
    Friend WithEvents FeatureUnavailableButton As System.Windows.Forms.Button
    Friend WithEvents LoremIpsumButton As System.Windows.Forms.Button
    Friend WithEvents StyleManager1 As DevComponents.DotNetBar.StyleManager
End Class
