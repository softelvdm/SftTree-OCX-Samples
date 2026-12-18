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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.webBrowser1 = New System.Windows.Forms.WebBrowser()
        Me.AxWindowsMediaPlayer1 = New AxWMPLib.AxWindowsMediaPlayer()
        Me.label1 = New System.Windows.Forms.Label()
        Me.AxSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.webBrowserPanel = New System.Windows.Forms.Panel()
        Me.sftHelperComponent1 = New Softelvdm.OCXHelper.SftHelperComponent(Me.components)
        CType(Me.AxWindowsMediaPlayer1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AxSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.webBrowserPanel.SuspendLayout()
        Me.SuspendLayout()
        '
        'webBrowser1
        '
        Me.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.webBrowser1.Location = New System.Drawing.Point(0, 0)
        Me.webBrowser1.MinimumSize = New System.Drawing.Size(20, 20)
        Me.webBrowser1.Name = "webBrowser1"
        Me.webBrowser1.Size = New System.Drawing.Size(437, 155)
        Me.webBrowser1.TabIndex = 5
        Me.webBrowser1.Url = New System.Uri("about:blank", System.UriKind.Absolute)
        '
        'AxWindowsMediaPlayer1
        '
        Me.AxWindowsMediaPlayer1.Enabled = True
        Me.AxWindowsMediaPlayer1.Location = New System.Drawing.Point(473, 213)
        Me.AxWindowsMediaPlayer1.Name = "AxWindowsMediaPlayer1"
        Me.AxWindowsMediaPlayer1.OcxState = CType(resources.GetObject("AxWindowsMediaPlayer1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxWindowsMediaPlayer1.Size = New System.Drawing.Size(219, 130)
        Me.AxWindowsMediaPlayer1.TabIndex = 14
        '
        'label1
        '
        Me.label1.Location = New System.Drawing.Point(698, 213)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(212, 93)
        Me.label1.TabIndex = 12
        Me.label1.Text = "These are controls that become Content Windows when the application runs. They ar" &
    "e placed on the form, so all their properties and event handlers are accessible " &
    "at design-time."
        Me.label1.Visible = False
        '
        'AxSftTree1
        '
        Me.AxSftTree1.Location = New System.Drawing.Point(12, 12)
        Me.AxSftTree1.Name = "AxSftTree1"
        Me.AxSftTree1.OcxState = CType(resources.GetObject("AxSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxSftTree1.Size = New System.Drawing.Size(445, 519)
        Me.AxSftTree1.TabIndex = 10
        '
        'webBrowserPanel
        '
        Me.webBrowserPanel.Controls.Add(Me.webBrowser1)
        Me.webBrowserPanel.Location = New System.Drawing.Point(473, 359)
        Me.webBrowserPanel.Name = "webBrowserPanel"
        Me.webBrowserPanel.Size = New System.Drawing.Size(437, 155)
        Me.webBrowserPanel.TabIndex = 11
        Me.webBrowserPanel.Visible = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(970, 543)
        Me.Controls.Add(Me.AxWindowsMediaPlayer1)
        Me.Controls.Add(Me.label1)
        Me.Controls.Add(Me.AxSftTree1)
        Me.Controls.Add(Me.webBrowserPanel)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Softel vdm, Inc. - ContentWindows Sample"
        CType(Me.AxWindowsMediaPlayer1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AxSftTree1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.webBrowserPanel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents webBrowser1 As System.Windows.Forms.WebBrowser
    Private WithEvents AxWindowsMediaPlayer1 As AxWMPLib.AxWindowsMediaPlayer
    Private WithEvents label1 As System.Windows.Forms.Label
    Private WithEvents AxSftTree1 As AxSftTreeLib80.AxSftTree
    Private WithEvents webBrowserPanel As System.Windows.Forms.Panel
    Private WithEvents sftHelperComponent1 As Softelvdm.OCXHelper.SftHelperComponent

End Class
