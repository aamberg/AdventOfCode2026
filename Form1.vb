Public Class Form1
    Dim SnowFlakes As SnowCloud

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For iDay As Integer = 1 To 12
            Me.AddDay(iDay)
        Next

        SnowFlakes = New SnowCloud(Me.PictureBox1.Size.Width, Me.PictureBox1.Size.Height)
        Timer1.Enabled = True
    End Sub


    Private Sub AddDay(dayNumber As Integer)
        Dim className As String = "Day" & dayNumber.ToString("D2")
        Dim type As Type = Type.GetType("AdventOfCode2026." + className)
        Dim classExists As Boolean = type IsNot Nothing


        Dim gb As New GroupBox()
        gb.Height = 85
        gb.Text = "Day " & dayNumber
        flpMain.Controls.Add(gb)
        Dim btnFirstPart As New Button()
        btnFirstPart.Text = "First Part"
        btnFirstPart.Location = New Point(10, 20)
        btnFirstPart.Width = gb.Width - 20
        btnFirstPart.Enabled = classExists
        gb.Controls.Add(btnFirstPart)

        Dim btnSecondPart As New Button()
        btnSecondPart.Text = "Second Part"
        btnSecondPart.Location = New Point(10, 50)
        btnSecondPart.Width = gb.Width - 20
        btnSecondPart.Enabled = classExists
        gb.Controls.Add(btnSecondPart)

        If classExists Then
            Dim dayInstance As Object = Activator.CreateInstance(type)
            AddHandler btnFirstPart.Click, AddressOf dayInstance.ButtonSolutionPart1Click
            AddHandler btnSecondPart.Click, AddressOf dayInstance.ButtonSolutionPart2Click
        End If
    End Sub


    Private Sub PictureBox1_Paint(sender As Object, e As PaintEventArgs) Handles PictureBox1.Paint
        With e.Graphics
            For Each SnowFlake As SnowFlake In SnowFlakes
                .DrawLine(SnowFlake.sPen, SnowFlake.XX, SnowFlake.YY, SnowFlake.XX + 1, SnowFlake.YY)
            Next
            For Counter As Integer = 0 To Me.PictureBox1.Size.Width
                .DrawLine(Pens.White, Counter, SnowFlakes.stacker(Counter), Counter, Me.PictureBox1.Height)
            Next
        End With
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        SnowFlakes.NewFlake(15)

        SnowFlakes.Move()
        Me.PictureBox1.Refresh()
    End Sub
End Class
