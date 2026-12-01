Public Class SnowCloud
    Inherits List(Of SnowFlake)

    Private ReadOnly CloudWidth As Integer
    Public stacker(3000) As Integer
    Public rnd As New Random

    Sub New(ByVal Width As Integer, ByVal Height As Integer)
        CloudWidth = Width
        For Counter As Integer = 0 To stacker.Length - 1
            stacker(Counter) = Height
        Next
    End Sub

    Public Sub NewFlake(Optional ByVal NumberOfFlakes As Integer = 1)
        For a As Integer = 1 To NumberOfFlakes
            Me.Add(New SnowFlake(CloudWidth))
        Next
    End Sub


    Public Sub Move()
        Dim DeathRow As New List(Of SnowFlake)
        Dim DeltaX, DeltaY As Double

        For Each MyFlake As SnowFlake In Me
            DeltaX = (rnd.NextDouble() * 2) - 1
            DeltaY = rnd.NextDouble() * 6

            If DeltaY < 0.01 Then DeltaY = 0.01

            MyFlake.x = MyFlake.x + DeltaX
            MyFlake.y = MyFlake.y + DeltaY
            MyFlake.XX = MyFlake.x
            MyFlake.YY = MyFlake.y
            If MyFlake.x < 0 Or MyFlake.x > CloudWidth Then
                DeathRow.Add(MyFlake)
            Else
                If DeltaX <> 0 Then
                    If MyFlake.YY >= stacker(MyFlake.XX) Then
                        stacker(MyFlake.XX) -= 1
                        DeathRow.Add(MyFlake)
                    End If
                End If
            End If
        Next
        For Each MyFlake As SnowFlake In DeathRow
            Me.Remove(MyFlake)
        Next

        For Counter As Integer = 1 To Me.stacker.Length - 2
            If stacker(Counter) - stacker(Counter - 1) > 2 Then
                stacker(Counter) -= 1
                stacker(Counter - 1) += 1
            End If
            If stacker(Counter) - stacker(Counter + 1) > 2 Then
                stacker(Counter) -= 1
                stacker(Counter + 1) += 1
            End If
        Next
    End Sub


End Class


Public Class SnowFlake
    Public sPen As Pen
    Public x, y As Double
    Public XX, YY As Integer
    Public rnd1 As New Random

    Sub New(ByVal MaxSpawWidth As Integer)
        Dim RandomNumber As Integer = (((rnd1.Next And &HFF) / 2) + 128) And &HFF
        Dim CustomColor As Drawing.Color = Drawing.Color.FromArgb(RandomNumber, RandomNumber, RandomNumber, RandomNumber)
        sPen = New Pen(CustomColor)

        x = Int(Rnd(1) * MaxSpawWidth)
        y = 0

    End Sub
End Class