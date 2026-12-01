<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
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

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

    'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
    'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
    'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblHeader = New System.Windows.Forms.Label()
        Me.pbFinishedTasks = New System.Windows.Forms.ProgressBar()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.flpMain = New System.Windows.Forms.FlowLayoutPanel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PictureBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblHeader
        '
        Me.lblHeader.BackColor = System.Drawing.Color.Transparent
        Me.lblHeader.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeader.ForeColor = System.Drawing.Color.White
        Me.lblHeader.Location = New System.Drawing.Point(22, 9)
        Me.lblHeader.Name = "lblHeader"
        Me.lblHeader.Size = New System.Drawing.Size(820, 130)
        Me.lblHeader.TabIndex = 0
        Me.lblHeader.Text = "Advent of Code 2026" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Visual Basic Edition" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'pbFinishedTasks
        '
        Me.pbFinishedTasks.Location = New System.Drawing.Point(22, 468)
        Me.pbFinishedTasks.Maximum = 12
        Me.pbFinishedTasks.Name = "pbFinishedTasks"
        Me.pbFinishedTasks.Size = New System.Drawing.Size(829, 52)
        Me.pbFinishedTasks.Step = 1
        Me.pbFinishedTasks.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbFinishedTasks.TabIndex = 1
        '
        'lblProgress
        '
        Me.lblProgress.AutoSize = True
        Me.lblProgress.BackColor = System.Drawing.Color.Transparent
        Me.lblProgress.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.lblProgress.Location = New System.Drawing.Point(19, 452)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(53, 13)
        Me.lblProgress.TabIndex = 2
        Me.lblProgress.Text = "Fortschritt"
        '
        'flpMain
        '
        Me.flpMain.BackColor = System.Drawing.SystemColors.Control
        Me.flpMain.Location = New System.Drawing.Point(22, 151)
        Me.flpMain.Name = "flpMain"
        Me.flpMain.Size = New System.Drawing.Size(829, 281)
        Me.flpMain.TabIndex = 3
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Black
        Me.PictureBox1.Controls.Add(Me.lblHeader)
        Me.PictureBox1.Location = New System.Drawing.Point(22, 9)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = Me.lblHeader.Size
        Me.PictureBox1.TabIndex = 4
        Me.PictureBox1.TabStop = False
        '
        'Timer1
        '
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(863, 534)
        Me.Controls.Add(Me.flpMain)
        Me.Controls.Add(Me.lblProgress)
        Me.Controls.Add(Me.pbFinishedTasks)
        Me.Controls.Add(Me.PictureBox1)
        Me.Name = "Form1"
        Me.Text = "AdventOfCode 2026"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PictureBox1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeader As Label
    Friend WithEvents pbFinishedTasks As ProgressBar
    Friend WithEvents lblProgress As Label
    Friend WithEvents flpMain As FlowLayoutPanel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Timer1 As Timer
End Class
